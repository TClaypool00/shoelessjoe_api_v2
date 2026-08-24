using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.Core.Parameters;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ShoelessJoeAPI.DataAccess.Services
{
    /// <summary>
    /// Service for handling User related database operations and business logic
    /// </summary>
    public class UserService : ServiceHelper, IUserService
    {
        #region Protected Fields
        protected readonly string _userExistsByPhoneNumber;
        protected readonly string _userExistsByEmail;
        protected readonly string _passwordDoesNotMeetRequirementsMessage;
        #endregion

        #region Constructors
        public UserService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoUsersFoundMessage();
            _entityNotFoundMessage = _configuration.GetUserNotFoundMessage();
            _entityCreatedMessage = _configuration.GetUserCreatedMessage();
            _entityUpdatedMessage = _configuration.GetUserUpdatedMessage();
            _userExistsByPhoneNumber = _configuration.GePhoneNumberExistsMessage();
            _userExistsByEmail = _configuration.GetEmailExistsMessage();
        }
        #endregion

        #region Public Properties
        public string UnAuthorizeMessage => _configuration.GetUnauthorizedMessage();
        #endregion

        #region Public Methods
        public async Task<CoreUser> CreateAsync(CoreUser entity)
        {
            if (await _context.Users.ExistsByPhoneNumber(entity.PhoneNumber))
            {
                throw new ApplicationException(_userExistsByPhoneNumber);
            }

            if (await _context.Users.ExistsByEmail(entity.Email))
            {
                throw new ApplicationException(_userExistsByEmail);
            }

            if (!PasswordExtension.PasswordMeetsRequirements(entity.Password))
            {
                throw new ApplicationException(_configuration.GetPasswordDoesNotMeetRequirementsMessage());
            }

            var dataUser = Mapper.MapUser(entity);

            dataUser.Password = PasswordExtension.HashPassword(entity.Password);

            if (!dataUser.IsActive)
            {
                dataUser.IsActive = true;
            }

            await _context.Users.AddAsync(dataUser);
            await SaveAsync();

            entity.UserId = dataUser.UserId;
            entity.Password = null; 
            entity.Message = _entityCreatedMessage;

            return entity;
        }

        public async Task<Tuple<List<CoreUser>, List<int>>> GetAllAsync(BaseParameters parameters)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            parameters.Search ??= string.Empty;
            IQueryable<User> query = _context.Users;

            ConfigureIndex(parameters.Index);

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                parameters.Search = parameters.Search.ToLower().Trim();

#pragma warning disable
                query = query.Where(a => a.FirstName.ToLower().Contains(parameters.Search) || a.LastName.ToLower().Contains(parameters.Search) || a.Email.ToLower().Contains(parameters.Search) || a.PhoneNumber.ToLower().Contains(parameters.Search));
#pragma warning enable
            }

            if (parameters.DateCreated.HasValue)
            {
                query = query.Where(a => a.DateCreated.Date == parameters.DateCreated.Value.Date);
            }

            if (parameters.IsActive.HasValue)
            {
                query = query.Where(a => a.IsActive == parameters.IsActive.Value);
            }

            var users = await query
                .Select(DataUserExtension.GetMultiExpression())
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (users.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreUsers = new List<CoreUser>();

            for (int i = 0; i < users.Count; i++)
            {
                coreUsers.Add(Mapper.MapUser(users[i]));
            }

            List<int> pages = null;

            pages = await TablesExtension<User>.GetIndexesAsync(pages, parameters, query, _configuration);

            return new Tuple<List<CoreUser>, List<int>>(coreUsers, pages);
        }

        public async Task<CoreUser> GetByIdAsync(int id)
        {
            if (!await _context.Users.ExistsByIdAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!_httpContextAccessor.IdMatchesUserId(id, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            var dataUser = await _context.Users.GetUserById(id);

            if (isAdmin)
            {
                dataUser.Roles = await _context.Roles.GetRolesByUserId(id);
            }

            return Mapper.MapUser(dataUser);
        }

        public async Task<string> ChangePasswordAsync(string token, string oldPassword, string newPassword)
        {
            var passwordRequest = await _context.PasswordChangeRequests
                .FirstOrDefaultAsync(a => a.Token == token);

            if (passwordRequest is null)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            if (passwordRequest.DateCompleted.HasValue)
            {
                throw new ApplicationException(_configuration.GetPasswordChangeRequestErrorMessage("NotValid"));
            }

            if (passwordRequest.TokenExpired(_configuration.GetPasswordChangeRequestExpirationInMinutes()))
            {
                throw new ApplicationException(_configuration.GetPasswordChangeRequestErrorMessage("Expired"));
            }

            string message = await ChangePasswordAsync(passwordRequest.UserId, oldPassword, newPassword);

            passwordRequest.DateCompleted = DateTime.UtcNow;

            await SaveAsync();

            return message;
        }

        public async Task<string> ChangePasswordAsync(int id, string oldPassword, string newPassword)
        {
            bool loggedIn = _httpContextAccessor.HttpContext.User.Identity.IsAuthenticated;

            bool isAdmin;

            if (loggedIn)
            {
                isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());
            }
            else
            {
                isAdmin = false;
            }

            if (loggedIn && !_httpContextAccessor.IdMatchesUserId(id, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.Users.AnyAsync(a => a.UserId == id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataUser = await _context.Users.FindAsync(id);

            if (!PasswordExtension.VerifyPassword(oldPassword, dataUser.Password))
            {
                throw new ApplicationException(_configuration.GetInvalidCredentialsMessage());
            }

            if (!PasswordExtension.PasswordMeetsRequirements(newPassword))
            {
                throw new ApplicationException(_configuration.GetPasswordDoesNotMeetRequirementsMessage());
            }

            dataUser.Password = PasswordExtension.HashPassword(newPassword);

            var activity = Mapper.MapActivity([_configuration.GetPasswordHasbeenChangedMessage()], id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration["PasswordChangeRequest:OKMessages:PasswordChangedSuccessfulMessage"];

        }

        public async Task<CoreUser> LoginAsync(CoreUser user)
        {
            string normalizedEmail = user.Email.NormalizeForComparison();

            if (!await _context.Users.AnyAsync(a => a.Email.NormalizeForComparison() == normalizedEmail))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataUser = await _context.Users
                .Select(DataUserExtension.GetLoginExpression())
                .FirstOrDefaultAsync(a => a.Email.NormalizeForComparison() == normalizedEmail);

            if (!PasswordExtension.VerifyPassword(user.Password, dataUser.Password))
            {
                throw new ApplicationException(_configuration.GetInvalidCredentialsMessage());
            }

            user = Mapper.MapUser(dataUser);

            var claims = GenerateClaims(dataUser);

            user.Token = GenerateToken(claims);

            //BSA Rule: Do not return password or roles in response
            user.Password = null;
            user.Roles = null;

            var refreshToken = await _context.RefreshTokens.GetNewRefreshToken(user.UserId, _configuration.GetRefreshTokenLength());

            await _context.RefreshTokens.AddAsync(refreshToken);
            await SaveAsync();

            user.RefreshToken = refreshToken.Token;

            return user;
        }

        public async Task<Tuple<string, string>> RefreshAccessToken(string accessToken, string refreshToken)
        {
            var tokenValidationParameters = JWTExtension.GetValidationParameters(_configuration, false);

            RefreshToken newRefreshToken = null;

            var tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken securityToken;

            var prinicipal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out securityToken);
            var jwtSecuirtyToken = securityToken as JwtSecurityToken;

            if (jwtSecuirtyToken is null || !jwtSecuirtyToken.ValidToken())
            {
                throw new ApplicationException(_configuration.GetInvalidTokenMessage());
            }

            var dataRefreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(a => a.Token == refreshToken && a.UserId == prinicipal.Claims.GetUserId());

            if (dataRefreshToken is null)
            {
                throw new ApplicationException(_configuration.GetJWTErrorMessage("InvalidRefreshTokenMessage"));
            }

            if (DateTime.UtcNow > dataRefreshToken.DateCreated.ToUniversalTime().AddDays(_configuration.GetRefreshTokenExpirationInDays()))
            {
                newRefreshToken = await _context.RefreshTokens.GetNewRefreshToken(dataRefreshToken.UserId, _configuration.GetRefreshTokenLength());
                await _context.RefreshTokens.AddAsync(newRefreshToken);

                _context.RefreshTokens.Remove(dataRefreshToken);

                await SaveAsync();

                dataRefreshToken = null;
            }

            DateTime? lastUpdated = await _context.Activities.GetLastUpdateDateAsync(prinicipal.Claims.GetUserId());
            DateTime? claimsLastChecked = prinicipal.Claims.GetLastUpdatedClaim();
            List<Claim> claims;

            if (lastUpdated != claimsLastChecked)
            {
                var dataUser = await _context.Users
                    .Where(a => a.UserId == prinicipal.Claims.GetUserId())
                    .Select(DataUserExtension.GetLoginExpression(lastUpdated))
                    .FirstOrDefaultAsync();

                claims = GenerateClaims(dataUser);
            }
            else
            {
                claims = prinicipal.Claims.ToList();
            }

            string newAccessToken = GenerateToken(claims);

            if (newRefreshToken is not null)
            {
                return new Tuple<string, string>(newAccessToken, newRefreshToken.Token);
            }

            return new Tuple<string, string>(newAccessToken, refreshToken);
        }

        public async Task<string> LogoutAsync(string accessToken, string refreshToken)
        {
            var dataRefreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(a => a.UserId == _httpContextAccessor.GetUserId() && a.Token == refreshToken);

            var blacklistedToken = new BlacklistedAccessToken
            {
                AccessToken = accessToken
            };

            _context.RefreshTokens.Remove(dataRefreshToken);

            await _context.BlacklistedAccessTokens.AddAsync(blacklistedToken);

            await SaveAsync();

            return _configuration.GetLogoffSuccessfulMessage();
        }

        public async Task<string> DeleteAsync(int id)
        {
            if (!await _context.Users.ExistsByIdAsync(id))
            {
                throw new ApplicationException(_entityNotFoundMessage);
            }

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!_httpContextAccessor.IdMatchesUserId(id, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            var dataUser = await _context.Users.FindAsync(id);

            if (!dataUser.IsActive)
            {
                throw new ApplicationException(_configuration.GetUserMarkedInactiveMessage());
            }

            dataUser.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataUser.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetUserDeletedOKMessage();
        }

        public async Task<CoreUser> UpdateAsync(CoreUser entity)
        {
            if (!await _context.Users.ExistsByIdAsync(entity.UserId))
            {
                throw new ApplicationException(_entityNotFoundMessage);
            }

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!_httpContextAccessor.IdMatchesUserId(entity.UserId, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!isAdmin && entity.Roles != null && entity.Roles.Count > 0)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            var dataUser = await _context.Users.FindAsync(entity.UserId);

            if (!dataUser.IsActive && _httpContextAccessor.IdMatchesUserId(dataUser.UserId))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (await _context.Users.ExistsByPhoneNumber(entity.PhoneNumber, entity.UserId))
            {
                throw new ApplicationException(_userExistsByPhoneNumber);
            }

            if (await _context.Users.ExistsByEmail(entity.Email, entity.UserId))
            {
                throw new ApplicationException(_userExistsByEmail);
            }

            if (!string.IsNullOrEmpty(entity.Password))
            {
                throw new ApplicationException(_configuration.GetPasswordCannotBeUpdatedMessage());
            }

            Activity activity = null;
            var changes = new List<string>();

            if (dataUser.FirstName != entity.FirstName)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataUser.FirstName), dataUser.FirstName, entity.FirstName));
                dataUser.FirstName = entity.FirstName;
            }

            if (dataUser.LastName != entity.LastName)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataUser.LastName), dataUser.LastName, entity.LastName));
                dataUser.LastName = entity.LastName;
            }

            if (dataUser.Email != entity.Email)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataUser.Email), dataUser.Email, entity.Email));
                dataUser.Email = entity.Email;
            }

            if (dataUser.PhoneNumber != entity.PhoneNumber)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataUser.PhoneNumber), dataUser.PhoneNumber, entity.PhoneNumber));
                entity.PhoneNumber = entity.PhoneNumber;
            }

            if (isAdmin)
            {
                List<Role> formRoles = new List<Role>();

                for (int i = 0; i < entity.Roles.Count; i++)
                {
                    formRoles.Add(Mapper.MapRole(entity.Roles[i]));
                }

                var dataRoles = await _context.Roles.GetRolesByUserId(entity.UserId);
                var rolesToAdd = dataRoles.Except(formRoles).ToList();
                var rolesToRemove = formRoles.Except(dataRoles).ToList();

                if (rolesToAdd.Count > 0)
                {
                    for (int i = 0; i < rolesToAdd.Count; i++)
                    {
                        _context.UserRoles.Add(new UserRole
                        {
                            RoleId = rolesToAdd[i].RoleId,
                            UserId = entity.UserId
                        });

                        changes.Add(_configuration.CreateUserRoleAddMessage(rolesToAdd[i].RoleName));
                    }
                }

                if (rolesToRemove.Count > 0)
                {
                    var roleIdsToRemove = rolesToRemove.Select(a => a.RoleId).ToList();

                    var userRoles = await _context.UserRoles.Where(a => a.UserId == entity.UserId && roleIdsToRemove.Contains(a.RoleId))
                        .ToListAsync();

                    _context.UserRoles.RemoveRange(userRoles);

                    for (int i = 0; i < rolesToRemove.Count; i++)
                    {
                        changes.Add(_configuration.CreateUserRoleRemoveMessage(rolesToRemove[i].RoleName));
                    }
                }

                isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

                if (isAdmin)
                {
                    dataUser.Roles = await _context.Roles.GetRolesByUserId(entity.UserId);
                }
            }

            if (changes.Count > 0)
            {
                activity = Mapper.MapActivity(changes, dataUser.UserId);

                await _context.Activities.AddAsync(activity);

                await SaveAsync();
            }

            return entity;
        }

        public async Task<string> SubmitChangePasswordRequestAsync(string email)
        {
            int? userId = await _context.Users.GetUserIdByEmailAsync(email);

            PasswordChangeRequest passwordRequest;

            if (!userId.HasValue)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            passwordRequest = await _context.PasswordChangeRequests
                .FirstOrDefaultAsync(a => a.UserId == userId.Value);

            if (passwordRequest == null || passwordRequest.DateCompleted.HasValue || passwordRequest.TokenExpired(_configuration.GetPasswordChangeRequestExpirationInMinutes()))
            {
                if (passwordRequest is not null)
                {
                    _context.PasswordChangeRequests.Remove(passwordRequest);
                }

                var newPasswordRequest = NewPasswordCR(userId.Value);

                await _context.PasswordChangeRequests.AddAsync(newPasswordRequest);

                await SaveAsync();

                if (passwordRequest is null)
                {
                    return _configuration.GetPasswordChangeRequestOKMessage("Created");
                }
                else
                {
                    return _configuration.GetPasswordChangeRequestOKMessage("Resent");
                }

                //TODO: Implment functinoality to send an email afterwards
            }

            throw new ApplicationException(_configuration.GetPasswordChangeRequestErrorMessage("StillValid"));
        }

        public async Task<CoreUserIsValid> UserIsValid(string token)
        {
            bool tokenIsBlackListed = await _context.BlacklistedAccessTokens.AnyAsync(a => a.AccessToken == token);

            bool userIsActive = await _context.Users
                .Where(a => a.UserId == _httpContextAccessor.GetUserId())
                .Select(a => a.IsActive)
                .FirstOrDefaultAsync();

            return new CoreUserIsValid
            {
                UserIsActive = userIsActive,
                TokenIsBlacklisted = tokenIsBlackListed
            };
        }
        #endregion

        #region Private Methods
        private string GenerateToken(IEnumerable<Claim> claims)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            byte[] key = _configuration.GetSecretKeyByte();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                IssuedAt = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddMinutes(_configuration.GetTokenExpiryMinutes()),
                Issuer = _configuration.GetIssuer(),
                Audience = _configuration.GetAudience(),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        private PasswordChangeRequest NewPasswordCR(int userId)
        {
            return new PasswordChangeRequest
            {
                Token = Guid.NewGuid().ToString(),
                UserId = userId
            };
        }

        private List<Claim> GenerateClaims(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim("FirstName", user.FirstName),
                new Claim("LastName", user.LastName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.MobilePhone, user.PhoneNumber),
                new Claim("LastUpdated", user.LastUpdated?.ToString())
            };

            if (user.RoleNames != null && user.RoleNames.Count > 0)
            {
                for (int i = 0; i < user.RoleNames.Count; i++)
                {
                    claims.Add(new Claim(ClaimTypes.Role, user.RoleNames[i]));
                }
            }

            return claims;
        }
        #endregion
    }
}
