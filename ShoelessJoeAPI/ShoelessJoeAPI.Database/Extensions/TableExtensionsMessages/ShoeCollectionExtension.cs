using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    /// <summary>
    /// Extension methods for ShoeCollection related messages. These methods utilize the IConfigurationExtension to construct messages based on the appsettings.json configuration.
    /// </summary>
    public static class ShoeCollectionExtension
    {
        #region Public Methods
        public static string GetNoShoeCollectionsFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.ShoeCollection);
        }

        public static string GetShoeCollectionNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.ShoeCollection);
        }

        public static string GetShoeCollectionCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.ShoeCollection);
        }

        public static string GetShoeCollectionUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.ShoeCollection);
        }

        public static string GetShoeCollectionAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.ShoeCollection);
        }

        //TODO: Remove these two methods
        public static string GetShoeCollectionToString(this ShoeCollection shoeCollection)
        {
            return $"{nameof(shoeCollection)}| {nameof(shoeCollection.User)}: {shoeCollection.User.FirstName} {shoeCollection.User.LastName} {nameof(shoeCollection.DateCreated)}: {shoeCollection.DateCreated.ToShortDateString()} {nameof(shoeCollection.Model)}: {shoeCollection.Model.Name} {shoeCollection.Model.Manufacturer}: {shoeCollection.Model.Manufacturer.ManufacturerName}";
        }

        public static string GetShoeCollectionToString(this CoreShoeCollection shoeCollection)
        {
            return $"{nameof(shoeCollection)}| {nameof(shoeCollection.User)}: {shoeCollection.User.FirstName} {shoeCollection.User.LastName} {nameof(shoeCollection.DateCreated)}: {shoeCollection.DateCreated.ToShortDateString()} {nameof(shoeCollection.Model)}: {shoeCollection.Model.Name} {shoeCollection.Model.Manufacturer}: {shoeCollection.Model.Manufacturer.ManufacturerName}";
        }
        #endregion
    }
}
