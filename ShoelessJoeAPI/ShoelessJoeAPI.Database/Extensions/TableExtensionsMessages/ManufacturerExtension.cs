using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve messages related to the Manufacturer table from appsettings.json.
    /// </summary>
    public static class ManufacturerExtension
    {
        #region Public Methods
        public static string GetNoManufacturersFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.Manufacturer);
        }

        public static string GetManufacturerNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.Manufacturer);
        }

        public static string GetManufacturerCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.Manufacturer);
        }

        public static string GetManufacturerUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.Manufacturer);
        }

        public static string GetManufacturerAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.Manufacturer);
        }

        public static string GetManufactuererMarkedInactiveMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityMarkedIsActiveMessage(IConfigurationExtension.Tables.Manufacturer);
        }

        public static string GetManufacturerDeleteOKMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityDeletedMessage(IConfigurationExtension.Tables.Manufacturer);
        }
        #endregion
    }
}
