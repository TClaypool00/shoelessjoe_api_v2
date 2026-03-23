using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve shoe-specific messages from appsettings.json.
    /// </summary>
    public static class ShoeExtension
    {
        #region Public Methods
        public static string GetNoShoesFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeMarkedInactiveMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityMarkedIsActiveMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeDeletedOKMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityDeletedMessage(IConfigurationExtension.Tables.Shoe);
        }
        #endregion
    }
}
