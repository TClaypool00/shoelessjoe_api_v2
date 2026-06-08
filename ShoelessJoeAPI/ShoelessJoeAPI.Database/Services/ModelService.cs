using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    /// The ModelService class provides methods for managing Models in the database. It implements the IModelService interface and extends the ServiceHelper class to utilize common functionality and properties. This service includes methods for creating, retrieving, and updating shoe models, as well as handling various filtering options when retrieving multiple models. It also incorporates error handling to manage cases where entities are not found or when unauthorized access is attempted.
    /// </summary>
    public class ModelService : ServiceHelper, IModelService
    {
        #region Constructors
        public ModelService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoModelsFoundMessage();
            _entityNotFoundMessage = _configuration.GetModelNotFoundMessage();
            _entityCreatedMessage = _configuration.GetModelCreatedMessage();
            _entityUpdatedMessage = _configuration.GetModelUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetModelAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CoreModel> CreateAsync(CoreModel entity)
        {
            if (!await _context.Manufacturers.ManufacturerExistsAsync(entity.Manufacturer.ManufacturerId))
            {
                throw new ShoelessJoeNotFound(_configuration.GetManufacturerNotFoundMessage());
            }

            if (!await _context.Models.ModelExistsAsync(entity.Name, entity.Manufacturer.ManufacturerId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataModel = Mapper.MapModel(entity);

            await _context.Models.AddAsync(dataModel);
            await SaveAsync();

            entity.ModelId = dataModel.ModelId;
            entity.Message = _entityCreatedMessage;

            return entity;
        }

        public async Task<List<CoreModel>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, int? manufacturerId = null, DateTime? dateCreated = null)
        {
            ConfigureIndex(index);
            IQueryable<Model> query = _context.Models;
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin && isActive.HasValue && isActive.Value != true)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();

                query = query.Where(m => m.Name.ToLower().Trim().Contains(search) || m.Manufacturer.ManufacturerName.ToLower().Trim().Contains(search));
            }

            if (isActive.HasValue)
            {
                if (isActive == false)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(m => m.IsActive == isActive.Value);
            }

            if (manufacturerId.HasValue)
            {
                query = query.Where(a => a.Manufacturer.ManufacturerId == manufacturerId.Value);
            }

            if (dateCreated.HasValue)
            {
                query = query.Where(m => m.DateCreated.Date == dateCreated.Value.Date);
            }

            var models = await query
                .Select(DataModelExtension.GetExpression())
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (models.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreModels = new List<CoreModel>();

            for (int i = 0; i < models.Count; i++)
            {
                coreModels.Add(Mapper.MapModel(models[i]));
            }

            return coreModels;
        }

        public Task<List<CoreModel>> GetAllAsync(int? index = null)
        {
            return GetAllAsync(index, null);
        }

        public Task<List<CoreModel>> GetAllAsync(int? index = null, string search = null)
        {
            return GetAllAsync(index, search, null, null);
        }

        public Task<List<CoreModel>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null)
        {
            return GetAllAsync(index, search, isActive, null, null);
        }

        public Task<CoreModel> GetByIdAsync(int id)
        {
            return GetByIdAsync(id, null);
        }

        public async Task<CoreModel> GetByIdAsync(int id, bool? includeDropDowns = null)
        {
            if (!includeDropDowns.HasValue)
            {
                includeDropDowns = false;
            }

            if (!await _context.Models.ModelExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            var dataModel = await _context.Models
                .Select(DataModelExtension.GetExpression())
                .FirstOrDefaultAsync(a => a.ModelId == id);

            if (includeDropDowns.Value == true)
            {
                dataModel.ManufacturerDropDownItems = await _context.Manufacturers
                    .GetManufacturerDropDown(_configuration.GetStandardTakeValue());
            }


            return Mapper.MapModel(dataModel);
        }

        public async Task<CoreModel> UpdateAsync(CoreModel entity)
        {
            if (!await _context.Models.ModelExistsAsync(entity.ModelId))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            if (!await _context.Manufacturers.ManufacturerExistsAsync(entity.Manufacturer.ManufacturerId))
            {
                throw new ShoelessJoeNotFound(_configuration.GetManufacturerNotFoundMessage());
            }

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            var dataModel = await _context.Models
                .FindAsync(entity.ModelId);

            var changes = new List<string>();

            if (dataModel.Name.Trim() != entity.Name)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataModel.Name), dataModel.Name, entity.Name));
                dataModel.Name = entity.Name;
            }

            if (dataModel.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataModel.IsActive), dataModel.IsActive, entity.IsActive));
                dataModel.IsActive = entity.IsActive;
            }

            if (dataModel.ManufacturerId != entity.Manufacturer.ManufacturerId)
            {
                string oldManufactuererName = await _context.Manufacturers.GetManufacturerNameById(dataModel.ManufacturerId);
                string newManufactuererName = await _context.Manufacturers.GetManufacturerNameById(entity.Manufacturer.ManufacturerId);

                changes.Add(_configuration.CreateActvityMessage(nameof(dataModel.Manufacturer), oldManufactuererName, newManufactuererName));
                dataModel.ManufacturerId = entity.Manufacturer.ManufacturerId;
            }

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, null, null, dataModel.ModelId);

                await _context.Activities.AddAsync(activity);

                await SaveAsync();
            }

            entity.Message = _entityUpdatedMessage;

            return entity;
        }

        public async Task<string> DeleteAsync(int id)
        {
            if (!await _context.Models.ModelExistsAsync(id))
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            var dataModel = await _context.Models
                .FindAsync(id);

            if (!dataModel.IsActive)
            {
                throw new ApplicationException(_configuration.GetModelAlreadyMakredInactiveMessage());
            }

            dataModel.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataModel.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetModelDeletedOKMessage();
        }
        #endregion
    }
}
