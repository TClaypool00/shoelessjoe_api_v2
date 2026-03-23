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
    /// A service class that provides CRUD operations for Role entities. This class interacts with the database context to perform operations such as creating, retrieving, and updating roles. It also includes authorization checks to ensure that only admin users can perform these operations, and it uses configuration settings to manage standard messages for various outcomes (e.g., entity not found, entity created, etc.).
    /// </summary>
    public class RoleService : ServiceHelper, IRoleService
    {
        #region Constructors
        public RoleService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoRolesFoundMessage();
            _entityNotFoundMessage = _configuration.GetRoleNotFoundMessage();
            _entityCreatedMessage = _configuration.GetRoleCreatedMessage();
            _entityUpdatedMessage = _configuration.GetRoleUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetRoleAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CoreRole> CreateAsync(CoreRole entity)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (await _context.Roles.RoleExistsAsync(entity.RoleName))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataRole = Mapper.MapRole(entity);

            await _context.Roles.AddAsync(dataRole);

            await SaveAsync();

            entity.RoleId = dataRole.RoleId;
            entity.Message = _entityCreatedMessage;

            return entity;
        }

        public Task<List<CoreRole>> GetAllAsync(int? index = null)
        {
            return GetAllAsync(index, null);
        }

        public async Task<List<CoreRole>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            ConfigureIndex(index);

            IQueryable<Role> query = _context.Roles;

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();

                query = query.Where(a => a.RoleName.ToLower().Trim().Contains(search));
            }

            if (isActive.HasValue)
            {
                query = query.Where(a => a.IsActive ==  isActive.Value);
            }

            if (dateCreated.HasValue)
            {
                query = query.Where(a => a.DateCreated.Date == dateCreated.Value.Date);
            }

            var roles = await query
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (roles.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreRoles = new List<CoreRole>();

            for (int i = 0; i < roles.Count; i++)
            {
                coreRoles.Add(Mapper.MapRole(roles[i]));
            }

            return coreRoles;
        }

        public Task<List<CoreRole>> GetAllAsync(int? index = null, string search = null)
        {
            return GetAllAsync(index, search, null);
        }

        public async Task<CoreRole> GetByIdAsync(int id)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.Roles.RoleExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var role = await _context.Roles
                .FirstOrDefaultAsync(a => a.RoleId == id);

            return Mapper.MapRole(role);
        }

        public async Task<CoreRole> UpdateAsync(CoreRole entity)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.Roles.RoleExistsAsync(entity.RoleId))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            if (await _context.Roles.RoleExistsAsync(entity.RoleName, entity.RoleId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataRole = await _context.Roles.FindAsync(entity.RoleId);

            var changes = new List<string>();

            if (dataRole.RoleName != entity.RoleName)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.RoleName), dataRole.RoleName, entity.RoleName));
                dataRole.RoleName = entity.RoleName;
            }

            if (dataRole.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.IsActive), dataRole.IsActive, entity.IsActive));
                dataRole.IsActive = entity.IsActive;
            }

            if (changes.Count > 0)
            {
                var dataActivity = Mapper.MapActivity(changes, null, dataRole.RoleId);

                await _context.Activities.AddAsync(dataActivity);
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
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.Roles.RoleExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataRole = await _context.Roles.FindAsync(id);

            if (!dataRole.IsActive)
            {
                throw new ApplicationException(_configuration.GetRoleMarkedInactiveMessage());
            }

            dataRole.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataRole.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetRoleDeletedOKMessage();
        }
        #endregion
    }
}
