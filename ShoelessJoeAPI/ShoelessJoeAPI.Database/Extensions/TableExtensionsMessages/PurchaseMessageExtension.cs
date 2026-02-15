using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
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
        #endregion
    }
}
