using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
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
        #endregion
    }
}
