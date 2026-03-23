using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.IServices;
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

        public async Task<List<CoreUserRole>> GetAllAsync(int? index = null, string search = null, int? userId = null, int? roleId = null, bool? isActive = null, DateTime? dateCreated = null)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ApplicationException(_configuration.GetUnauthorizedMessage());
            }

            ConfigureIndex(index);

            IQueryable<UserRole> query = _context.UserRoles;

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();

                query = query.Where(x => x.User.FirstName.Contains(search) || x.User.LastName.Contains(search) || x.Role.RoleName.Contains(search));
            }

            if (userId.HasValue)
            {
                query = query.Where(x => x.UserId == userId.Value);
            }

            if (roleId.HasValue)
            {
                query = query.Where(x => x.RoleId == roleId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            if (dateCreated.HasValue)
            {
                query = query.Where(x => x.DateCreated.Date == dateCreated.Value.Date);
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

            return coreUserRoles;
        }

        public Task<List<CoreUserRole>> GetAllAsync(int? index = null)
        {
            return GetAllAsync(index, null);
        }

        public Task<List<CoreUserRole>> GetAllAsync(int? index = null, string search = null)
        {
            return GetAllAsync(index, search, null, null);
        }

        public Task<List<CoreUserRole>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null)
        {
            return GetAllAsync(index, search, null, null);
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
