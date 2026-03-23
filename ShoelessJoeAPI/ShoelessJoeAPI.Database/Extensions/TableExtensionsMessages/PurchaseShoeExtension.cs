using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve messages related to the PurchaseShoe table from appsettings.json.
    /// </summary>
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
        public static string GetPurchaseShoeMakredInActiveMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityMarkedIsActiveMessage(IConfigurationExtension.Tables.PurchaseShoe);
        }
        public static string GetPurchaseShoeDeletedOKMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityDeletedMessage(IConfigurationExtension.Tables.PurchaseShoe);
        }
        #endregion
    }
}
