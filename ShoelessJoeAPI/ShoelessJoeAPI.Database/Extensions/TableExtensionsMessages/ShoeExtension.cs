using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    public static class ShoeExtension
    {
        #region Public Methods
        public static string GetNoShoesFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetNoEntitiesFoundMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeNotFoundMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityNotFoundMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeCreatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityCreatedMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeUpdatedMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityUpdatedMessage(IConfigurationExtension.Tables.Shoe);
        }
        public static string GetShoeAlreadyExistsMessage(this IConfiguration configuration)
        {
            return configuration.GetEntityAlreadyExistsMessage(IConfigurationExtension.Tables.Shoe);
        }

        public static string GetShoeIdsNotFound(this IConfiguration configuration, List<int> shoeIds)
        {
            return $"{configuration["TableErrorMessages:Shoe:ShoeIdsMessage"]} {string.Join(',', shoeIds)} {configuration["GlobalApplicationErrors:EntityNotFoundMessage"]}";
        }
        #endregion
    }
}
