using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve messages related to the File table from appsettings.json.
    /// </summary>
    public static class FileExtension
    {
        #region Public Methods
        public static string GetNoFilesFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.File);
        }

        public static string GetFileNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.File);
        }

        public static string GetFileCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.File);
        }

        public static string GetFileUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.File);
        }

        public static string GetFileAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.File);
        }

        public static string GetOnlyOnePrimaryPictureMessage(this IConfiguration configuration)
        {
            return configuration["TableErrorMessages:File:OnlyOnePrimaryPictureMessage"];
        }

        public static string GetPrimaryPictureNeededMessage(this IConfiguration configuration)
        {
            return configuration["TableErrorMessages:File:PrimaryPictureNeededMessage"];
        }

        public static string GetFileAlreadyInactiveMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityMarkedIsActiveMessage(IConfigurationExtension.Tables.File);
        }

        public static string GetFileDeletedOKMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityDeletedMessage(IConfigurationExtension.Tables.File);
        }
        #endregion
    }
}
