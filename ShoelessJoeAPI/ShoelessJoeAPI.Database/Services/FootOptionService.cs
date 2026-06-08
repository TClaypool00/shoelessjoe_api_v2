using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;
using Microsoft.EntityFrameworkCore;

namespace ShoelessJoeAPI.DataAccess.Services
{
    /// <summary>
    /// Service for managing foot options, which are likely attributes related to shoes in the application. This service provides methods for creating, retrieving, and updating foot options, and includes authorization checks to ensure that only admin users can perform certain actions. It also handles various scenarios such as checking for existing foot options, managing activity logs for changes, and returning appropriate messages based on the outcome of operations.
    /// </summary>
    public class FootOptionService : ServiceHelper, IFootOptionService
    {
        #region Constructors
        public FootOptionService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoFootOptionsFoundMessage();
            _entityNotFoundMessage = _configuration.GetFootOptionNotFoundMessage();
            _entityCreatedMessage = _configuration.GetFootOptionCreatedMessage();
            _entityUpdatedMessage = _configuration.GetFootOptionUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetFootOptionAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CoreFootOption> CreateAsync(CoreFootOption entity)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (await _context.FootOptions.FootOptionExistsAsync(entity.Name))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataFootOption = Mapper.MapFootOption(entity);

            await _context.FootOptions.AddAsync(dataFootOption);
            await SaveAsync();

            entity.FootOptionId = dataFootOption.FootOptionId;
            entity.Message = _entityCreatedMessage;

            return entity;
        }

        public Task<List<CoreFootOption>> GetAllAsync(int? index = null)
        {
            return GetAllAsync(index, null);
        }

        public Task<List<CoreFootOption>> GetAllAsync(int? index = null, string search = null)
        {
            return GetAllAsync(index, search, null);
        }

        public async Task<List<CoreFootOption>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null)
        {
            ConfigureIndex(index);

            IQueryable<FootOption> query = _context.FootOptions;
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();

                query = query.Where(f => f.Name.ToLower().Trim() == search);
            }

            if (isActive.HasValue)
            {
                if (!isAdmin && isActive == false)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(f => f.IsActive == isActive.Value);
            }

            if (dateCreated.HasValue)
            {
                query = query.Where(f => f.DateCreated.Date == dateCreated.Value.Date);
            }

            var footOptions = await query
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();


            if (footOptions.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreFootOptions = new List<CoreFootOption>();

            for (int i = 0; i < footOptions.Count; i++)
            {
                coreFootOptions.Add(Mapper.MapFootOption(footOptions[i]));
            }

            return coreFootOptions;
        }

        public async Task<CoreFootOption> GetByIdAsync(int id)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.FootOptions.FootOptionExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var footOption = await _context.FootOptions.FirstOrDefaultAsync(fo => fo.FootOptionId == id);

            return Mapper.MapFootOption(footOption);
        }

        public async Task<CoreFootOption> UpdateAsync(CoreFootOption entity)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.FootOptions.FootOptionExistsAsync(entity.FootOptionId))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            if (await _context.FootOptions.FootOptionExistsAsync(entity.Name, entity.FootOptionId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var footOption = await _context.FootOptions.FindAsync(entity.FootOptionId);

            var changes = new List<string>();

            if (footOption.Name != entity.Name)
            {
                changes.Add($"{_configuration.CreateActvityMessage(nameof(footOption.Name), footOption.Name, entity.Name)}");
                footOption.Name = entity.Name;
            }

            if (footOption.IsActive != entity.IsActive)
            {
                changes.Add($"{_configuration.CreateActvityMessage(nameof(footOption.IsActive), footOption.IsActive, entity.IsActive)}");
                footOption.IsActive = entity.IsActive;
            }

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, footOption.FootOptionId);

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
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.FootOptions.FootOptionExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var footOption = await _context.FootOptions.FindAsync(id);

            if (!footOption.IsActive)
            {
                throw new ApplicationException(_configuration.GetFootOptionMarkedInactiveMessage());
            }

            footOption.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(footOption.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetFootOptionDeleletedOKMessage();
        }
        #endregion
    }
}
