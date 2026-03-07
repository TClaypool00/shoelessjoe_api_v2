using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Errors;
using ShoelessJoeAPI.DataAccess.Extensions;

namespace ShoelessJoeAPI.DataAccess.Services
{
    /// <summary>
    /// A helper class for services that provides common functionality and properties, such as the database context, configuration, and standard messages. This class is intended to be inherited by specific service classes to reduce code duplication and centralize common logic.
    /// </summary>
    public abstract class ServiceHelper
    {
        #region Protected Fields
        protected ShoelessJoeDbContext _context;
        protected IConfiguration _configuration;
        protected int _index;

        #region Messages
        protected string _noEntitiesFoundMessage;
        protected string _entityNotFoundMessage;
        protected string _entityCreatedMessage;
        protected string _entityUpdatedMessage;
        protected string _entityAlreadyExistsMessage;
        #endregion

        #region Readonly Fields
        protected readonly IHttpContextAccessor _httpContextAccessor;
        #endregion
        #endregion

        #region Constructors
        protected ServiceHelper()
        {

        }

        protected ServiceHelper(ShoelessJoeDbContext context)
        {
            Construct(context);
        }

        protected ServiceHelper(IConfiguration configuration)
        {
            Construct(null, configuration);
        }

        protected ServiceHelper(ShoelessJoeDbContext context, IConfiguration configuration)
        {
            Construct(context, configuration);
        }

        protected ServiceHelper(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            Construct(context, configuration);
            _httpContextAccessor = httpContextAccessor;
        }
        #endregion

        #region Protected Methods
        protected void ConfigureIndex(int? index)
        {
            if (_configuration == null)
            {
                throw new InvalidOperationException(GlobalErrors.IConfigurationNotSet);
            }

            if (!index.HasValue || index == 0)
            {
                _index = 0;
            }
            else
            {
                _index = _configuration.GetStandardTakeValue() * index.Value;
            }
        }

        protected async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Private Methods
        private void Construct(ShoelessJoeDbContext context)
        {
            if (context != null)
            {
                _context = context;
            }
        }

        private void Construct(ShoelessJoeDbContext context, IConfiguration configuration)
        {
            Construct(context);
            _configuration = configuration;
        }
        #endregion
    }
}
