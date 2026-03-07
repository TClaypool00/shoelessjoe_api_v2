using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve messages related to the PasswordChangeRequest table from appsettings.json.
    /// </summary>
    public static class PasswordChangeRequestExtension
    {
        #region Public Methods
        public static string GetPasswordChangeRequestOKMessage(this IConfiguration configuration, string key)
        {
            return configuration[$"PasswordChangeRequest:OKMessages:{key}"];
        }

        public static int GetPasswordChangeRequestExpirationInMinutes(this IConfiguration configuration)
        {
            return int.Parse(configuration["PasswordChangeRequest:ExpirationTimeInMinutes"]);
        }

        public static string GetPasswordChangeRequestErrorMessage(this IConfiguration configuration, string key)
        {
            return configuration[$"PasswordChangeRequest:Errors:{key}"];
        }
        #endregion
    }
}
