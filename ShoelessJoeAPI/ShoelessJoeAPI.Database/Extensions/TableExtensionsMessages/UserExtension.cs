using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve user-related messages from appsettings.json.
    /// </summary>
    public static class UserExtension
    {
        #region Public Methods
        public static string GetNoUsersFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.User);
        }

        public static string GetUserNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.User);
        }

        public static string GetUserCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.User);
        }

        public static string GetUserUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.User);
        }

        public static string GePhoneNumberExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetTableErrorMessage(IConfigurationExtension.Tables.User, "PhoneNumber");
        }

        public static string GetEmailExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetTableErrorMessage(IConfigurationExtension.Tables.User, "Email");
        }

        public static string GetLogoffSuccessfulMessage(this IConfiguration configuration)
        {
            return configuration.GetTableOKMessage(IConfigurationExtension.Tables.User, "LogoffSuccessfulMessage");
        }

        public static string GetPasswordDoesNotMeetRequirementsMessage(this IConfiguration configuration)
        {
            return configuration.GetTableErrorMessage(IConfigurationExtension.Tables.User, "PasswordDoesNotMeetRequirements");
        }

        public static string GetPasswordCannotBeUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetTableErrorMessage(IConfigurationExtension.Tables.User, "PasswordCannotBeUpdated");
        }

        public static string GetInvalidCredentialsMessage(this IConfiguration configuration)
        {
            return configuration.GetTableErrorMessage(IConfigurationExtension.Tables.User, "InvalidCredentialsMessage");
        }

        public static string GetUserIsNotActiveMessage(this IConfiguration configuration)
        {
            return configuration.GetTableErrorMessage(IConfigurationExtension.Tables.User, "UserIsNotActiveMessage");
        }

        public static string GetUserOKMessage(this IConfiguration configuration, string key)
        {
            return configuration.GetTableOKMessage(IConfigurationExtension.Tables.User, key);
        }
        public static string GetUserMarkedInactiveMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityMarkedIsActiveMessage(IConfigurationExtension.Tables.User);
        }
        public static string GetUserDeletedOKMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityDeletedMessage(IConfigurationExtension.Tables.User);
        }
        #endregion
    }
}
