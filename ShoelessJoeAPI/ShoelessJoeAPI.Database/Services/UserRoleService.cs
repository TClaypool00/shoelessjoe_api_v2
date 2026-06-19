using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.Core.Parameters;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;

namespace ShoelessJoeAPI.DataAccess.Services
{
    /// <summary>
    /// Service for handling UserRole related database operations. Only Admin users can perform these operations.
    /// </summary>
    public class UserRoleService : ServiceHelper, IUserRoleService
    {
        #region Constructors
        public UserRoleService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoUserRolesFoundMessage();
            _entityNotFoundMessage = _configuration.GetUserRoleNotFoundMessage();
            _entityCreatedMessage = _configuration.GetUserRoleCreatedMessage();
            _entityUpdatedMessage = _configuration.GetUserRoleUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetUserRoleAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CoreUserRole> CreateAsync(CoreUserRole entity)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ApplicationException(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.Users.ExistsByIdAsync(entity.User.UserId))
            {
                throw new ShoelessJoeNotFound(_configuration.GetUserNotFoundMessage());
            }

            if (!await _context.Roles.RoleExistsAsync(entity.Role.RoleId))
            {
                throw new ShoelessJoeNotFound(_configuration.GetRoleNotFoundMessage());
            }

            if (await _context.UserRoles.UserRoleExistsAsync(entity.User.UserId, entity.Role.RoleId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataUserRole = Mapper.MapUserRole(entity);

            if (!dataUserRole.IsActive)
            {
                dataUserRole.IsActive = true;
            }

            await _context.UserRoles.AddAsync(dataUserRole);
            await SaveAsync();

            entity.UserRoleId = dataUserRole.UserRoleId;
            entity.Message = _entityCreatedMessage;
            entity.DateCreated = dataUserRole.DateCreated;

            return entity;
        }

        public async Task<Tuple<List<CoreUserRole>, List<int>>> GetAllAsync(UserRoleParameters parameters)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ApplicationException(_configuration.GetUnauthorizedMessage());
            }

            ConfigureIndex(parameters.Index);

            IQueryable<UserRole> query = _context.UserRoles;

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                parameters.Search = parameters.Search.ToLower().Trim();

                query = query.Where(x => x.User.FirstName.Contains(parameters.Search) || x.User.LastName.Contains(parameters.Search) || x.Role.RoleName.Contains(parameters.Search));
            }

            if (parameters.UserId.HasValue)
            {
                query = query.Where(x => x.UserId == parameters.UserId.Value);
            }

            if (parameters.RoleId.HasValue)
            {
                query = query.Where(x => x.RoleId == parameters.RoleId.Value);
            }

            if (parameters.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == parameters.IsActive.Value);
            }

            if (parameters.DateCreated.HasValue)
            {
                query = query.Where(x => x.DateCreated.Date == parameters.DateCreated.Value.Date);
            }

            var dataUserRoles = await query
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (dataUserRoles.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreUserRoles = new List<CoreUserRole>();

            for (int i = 0; i < dataUserRoles.Count; i++)
            {
                coreUserRoles.Add(Mapper.MapUserRole(dataUserRoles[i]));
            }

            List<int> pages = null;

            pages = await TablesExtension<UserRole>.GetIndexesAsync(pages, parameters, query, _configuration);

            return new Tuple<List<CoreUserRole>, List<int>>(coreUserRoles, pages);
        }

        public Task<Tuple<List<CoreUserRole>, List<int>>> GetAllAsync(BaseParameters parameters)
        {
            return GetAllAsync(parameters as UserRoleParameters);
        }

        public async Task<CoreUserRole> GetByIdAsync(int id)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ApplicationException(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.UserRoles.UserRoleExistsAsync(id))
            {
                throw new ApplicationException(_entityNotFoundMessage);
            }

            var dataUserRole = await _context.UserRoles
                .Select(DataUserRoleExtension.GetFullExpression())
                .FirstOrDefaultAsync(ur => ur.UserRoleId == id);

            return Mapper.MapUserRole(dataUserRole);
        }

        public async Task<CoreUserRole> UpdateAsync(CoreUserRole entity)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ApplicationException(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.UserRoles.UserRoleExistsAsync(entity.UserRoleId))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            if (await _context.UserRoles.UserRoleExistsAsync(entity.User.UserId, entity.Role.RoleId, entity.UserRoleId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataUserRole = await _context.UserRoles.FindAsync(entity.UserRoleId);

            if (!entity.IsActive && dataUserRole.IsActive && _httpContextAccessor.IdMatchesUserId(entity.User.UserId))
            {
                throw new ApplicationException(_configuration.GetUnauthorizedMessage());
            }

            var changes = new List<string>();

            if (dataUserRole.UserId != entity.User.UserId)
            {
                if (!await _context.Users.ExistsByIdAsync(entity.User.UserId))
                {
                    throw new ShoelessJoeNotFound(_configuration.GetUserNotFoundMessage());
                }

                string oldUser = await _context.Users.GetFullNameByUserId(dataUserRole.UserId);
                string newUser = await _context.Users.GetFullNameByUserId(entity.User.UserId);

                changes.Add(_configuration.CreateActvityMessage(nameof(dataUserRole.User), oldUser, newUser));

                dataUserRole.UserId = entity.User.UserId;
            }

            if (dataUserRole.RoleId != entity.Role.RoleId)
            {
                if (!await _context.Roles.RoleExistsAsync(entity.Role.RoleId))
                {
                    throw new ShoelessJoeNotFound(_configuration.GetRoleNotFoundMessage());
                }

                string oldRole = await _context.Roles.GetRoleNameByIdAsync(dataUserRole.RoleId);
                string newRole = await _context.Roles.GetRoleNameByIdAsync(entity.Role.RoleId);

                changes.Add(_configuration.CreateActvityMessage(nameof(dataUserRole.Role), oldRole, newRole));

                dataUserRole.RoleId = entity.Role.RoleId;
            }

            if (dataUserRole.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataUserRole.IsActive), dataUserRole.IsActive, entity.IsActive));
                dataUserRole.IsActive = entity.IsActive;
            }

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, null, null, null, dataUserRole.UserRoleId);

                await _context.Activities.AddAsync(activity);

                await SaveAsync();
            }

            entity.Message = _entityUpdatedMessage;

            return entity;
        }

        public async Task<string> DeleteAsync(int id)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ApplicationException(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.UserRoles.UserRoleExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataUserRole = await _context.UserRoles.FindAsync(id);

            if (!dataUserRole.IsActive)
            {
                throw new ApplicationException(_configuration.GetUserRoleMarkedIactiveMessage());
            }

            dataUserRole.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataUserRole.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, null, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetUserRoleDeleteOKMessage();
        }
        #endregion
    }
}
