using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    public static class PurchaseShoeExtension
    {
        #region Public Methods
        public static string GetNoPurchaseShoesFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.PurchaseShoe);
        }
        public static string GetPurchaseShoeNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.PurchaseShoe);
        }
        public static string GetPurchaseShoeCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.PurchaseShoe);
        }
        public static string GetPurchaseShoeUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.PurchaseShoe);
        }
        public static string GetPurchaseShoeAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.PurchaseShoe);
        }
        #endregion
    }
}
