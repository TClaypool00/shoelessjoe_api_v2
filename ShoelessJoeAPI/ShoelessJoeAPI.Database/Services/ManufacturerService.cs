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
    /// Service for managing manufacturers, providing methods to create, retrieve, and update manufacturer records in the database. This service includes validation to ensure that manufacturers are unique and that only authorized users can access or modify manufacturer data. It also handles the mapping between core models and data models, as well as activity logging for changes made to manufacturer records.
    /// </summary>
    public class ManufacturerService : ServiceHelper, IManufacturerService
    {
        #region Constructors
        public ManufacturerService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoManufacturersFoundMessage();
            _entityNotFoundMessage = _configuration.GetManufacturerNotFoundMessage();
            _entityCreatedMessage = _configuration.GetManufacturerCreatedMessage();
            _entityUpdatedMessage = _configuration.GetManufacturerUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetManufacturerAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CoreManufacturer> CreateAsync(CoreManufacturer entity)
        {
            if (await _context.Manufacturers.ManufacturerExistsAsync(entity.ManufacturerName))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataManufacturer = Mapper.MapManufacturer(entity);

            await _context.Manufacturers.AddAsync(dataManufacturer);
            await SaveAsync();

            entity.ManufacturerId = dataManufacturer.ManufacturerId;
            entity.Message = _entityCreatedMessage;

            return entity;
        }

        public Task<List<CoreManufacturer>> GetAllAsync(int? index = null)
        {
            return GetAllAsync(index, null);
        }

        public async Task<List<CoreManufacturer>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null)
        {
            ConfigureIndex(index);

            IQueryable<Manufacturer> query = _context.Manufacturers;

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();

                query = query.Where(a => a.ManufacturerName.ToLower().Trim() == search);
            }

            if (isActive.HasValue)
            {
                bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

                if (!isAdmin && isActive.Value != false)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }
            }

            if (dateCreated.HasValue)
            {
                query = query.Where(a => a.DateCreated.Date == dateCreated.Value.Date);
            }

            var dataManufacturers = await query
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (dataManufacturers == null || dataManufacturers.Count == 0)
            {
                throw new ApplicationException(_noEntitiesFoundMessage);
            }

            var coreManufacturers = new List<CoreManufacturer>();

            for (int i = 0; i < dataManufacturers.Count; i++)
            {
                coreManufacturers.Add(Mapper.MapManufacturer(dataManufacturers[i]));
            }

            return coreManufacturers;
        }

        public Task<List<CoreManufacturer>> GetAllAsync(int? index = null, string search = null)
        {
            return GetAllAsync(index, search, null);
        }

        public async Task<CoreManufacturer> GetByIdAsync(int id)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.Manufacturers.ManufacturerExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataManufacturer = await _context.Manufacturers.FirstOrDefaultAsync(a => a.ManufacturerId == id);

            return Mapper.MapManufacturer(dataManufacturer);
        }

        public async Task<CoreManufacturer> UpdateAsync(CoreManufacturer entity)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!await _context.Manufacturers.ManufacturerExistsAsync(entity.ManufacturerId))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            if (await _context.Manufacturers.ManufacturerExistsAsync(entity.ManufacturerName, entity.ManufacturerId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataManufacturer = await _context.Manufacturers.FindAsync(entity.ManufacturerId);

            var changes = new List<string>();

            if (dataManufacturer.ManufacturerName != entity.ManufacturerName)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataManufacturer.ManufacturerName), dataManufacturer.ManufacturerName, entity.ManufacturerName));
                dataManufacturer.ManufacturerName = entity.ManufacturerName;
            }

            if (dataManufacturer.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataManufacturer.IsActive), dataManufacturer.IsActive, entity.IsActive));
                dataManufacturer.IsActive = entity.IsActive;
            }

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, null, dataManufacturer.ManufacturerId);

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

            if (!await _context.Manufacturers.ManufacturerExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataManufacturer = await _context.Manufacturers.FindAsync(id);

            if (!dataManufacturer.IsActive)
            {
                throw new ApplicationException(_configuration.GetManufactuererMarkedInactiveMessage());
            }

            dataManufacturer.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataManufacturer.IsActive), true, false),
            };

            var activity = Mapper.MapActivity(changes, null, null, null, id);

            await SaveAsync();

            return _configuration.GetManufacturerDeleteOKMessage();
        }
        #endregion
    }
}
