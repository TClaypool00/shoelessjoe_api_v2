using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve messages related to PurchaseMessage entities from appsettings.json.
    /// </summary>
    public static class PurchaseMessageExtension
    {
        #region Public Methods
        public static string GetNoPurchaseMessagesFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.PurchaseMessage);
        }
        public static string GetPurchaseMessageNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.PurchaseMessage);
        }
        public static string GetPurchaseMessageCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.PurchaseMessage);
        }
        public static string GetPurchaseMessageUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.PurchaseMessage);
        }
        public static string GetPurchaseMessageAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.PurchaseMessage);
        }

        public static string GetPurchaseMessageMarkedInActiveMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityMarkedIsActiveMessage(IConfigurationExtension.Tables.PurchaseMessage);
        }
        public static string GetPurchaseMessageDeletedOKMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityDeletedMessage(IConfigurationExtension.Tables.PurchaseMessage);
        }
        #endregion
    }
}
