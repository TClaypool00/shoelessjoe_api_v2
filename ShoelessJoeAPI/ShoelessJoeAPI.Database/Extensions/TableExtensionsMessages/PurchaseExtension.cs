using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve messages related to the Purchase table from appsettings.json.
    /// </summary>
    public static class PurchaseExtension
    {
        #region Public Methods
        public static string GetNoPurchasesFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.Purchase);
        }

        public static string GetPurchaseNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.Purchase);
        }

        public static string GetPurchaseCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.Purchase);
        }

        public static string GetPurchaseUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.Purchase);
        }

        public static string GetPurchaseAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.Purchase);
        }

        public static string GetSoldOKMessage(this IConfiguration configuration)
        {
            return configuration.GetTableOKMessage(IConfigurationExtension.Tables.Purchase, "SoldMessage");
        }
        #endregion
    }
}
