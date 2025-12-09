using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Errors;
using ShoelessJoeAPI.DataAccess.Extensions;

namespace ShoelessJoeAPI.DataAccess.Services
{
    public abstract class ServiceHelper
    {
        #region Protected Fields
        protected ShoelessJoeDbContext _context;
        protected int _index;

        #region Readonly Fields
        protected readonly IConfiguration _configuration;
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
            _configuration = configuration;
        }

        protected ServiceHelper(ShoelessJoeDbContext context, IConfiguration configuration)
        {
            Construct(context);
            _configuration = configuration;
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
            _context = context;
        }
        #endregion
    }
}
