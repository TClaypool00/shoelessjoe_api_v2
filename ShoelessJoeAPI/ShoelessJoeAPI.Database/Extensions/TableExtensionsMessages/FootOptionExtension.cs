using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve FootOption-specific messages from appsettings.json.
    /// </summary>
    public static class FootOptionExtension
    {
        #region Public Methods
        public static string GetNoFootOptionsFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.FootOption);
        }
        public static string GetFootOptionNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.FootOption);
        }
        public static string GetFootOptionCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.FootOption);
        }
        public static string GetFootOptionUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.FootOption);
        }
        public static string GetFootOptionAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.FootOption);
        }
        public static string GetFootOptionDeleletedOKMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityDeletedMessage(IConfigurationExtension.Tables.FootOption);
        }
        public static string GetFootOptionMarkedInactiveMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityMarkedIsActiveMessage(IConfigurationExtension.Tables.FootOption);
        }
        #endregion
    }
}
