using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions
{
    /// <summary>
    /// Extension methods for IConfiguration to retrieve values from appsettings.json and construct messages.
    /// </summary>
    public static class IConfigurationExtension
    {
        #region Public Methods
        public static int GetStandardTakeValue(this IConfiguration configuration)
        {
            return int.Parse(GetValue(configuration, "StandardTakeValue"));
        }

        #region Messages
        #region Global Application Error Messages
        public static string GetNoEntitiesFoundMessage(this IConfiguration configuration, Tables tables)
        {
            return $"{tables.ToString().SplitCamelCase()}{GetValue(configuration, "GlobalApplicationErrors:NoEntitiesFoundMessage")}";
        }

        public static string GetEntityNotFoundMessage(this IConfiguration configuration, Tables tables)
        {
            return $"{tables.ToString().SplitCamelCase()} {GetValue(configuration, "GlobalApplicationErrors:EntityNotFoundMessage")}";
        }

        public static string GetNewEntityIdMustBeZeroMessage(this IConfiguration configuration)
        {
            return GetApplicationErrorMessage(configuration, "GlobalApplicationErrors:NewEntityIdMustBeZeroMessage");
        }

        public static string GetUnauthorizedMessage(this IConfiguration configuration)
        {
            return configuration["UnauthorizedMessage"];
        }

        public static string GetNickNameExistsMessage(this IConfiguration configuration)
        {
            return GetValue(configuration, "GlobalApplicationErrors:NicknameExistsMessage");
        }
        #endregion

        #region Global Application OK Messages
        public static string GetEntityCreatedMessage(this IConfiguration configuration, Tables tables)
        {
            return $"{tables.ToString().SplitCamelCase()} {GetValue(configuration, "GlobalApplicationOKMessages:EntityCreatedMessage")}";
        }

        public static string GetEntityUpdatedMessage(this IConfiguration configuration, Tables tables)
        {
            return $"{tables.ToString().SplitCamelCase()} {GetValue(configuration, "GlobalApplicationOKMessages:EntityUpdatedMessage")}";
        }

        public static string GetEntityDeletedMessage(this IConfiguration configuration, Tables tables)
        {
            return $"{tables.ToString().SplitCamelCase()} {GetValue(configuration, "GlobalApplicationOKMessages:EntityDeletedMessage")}";
        }
        #endregion

        #region Table Error Messages
        public static string GetTableErrorMessage(this IConfiguration configuration, Tables tables, string key)
        {
            return GetValue(configuration, $"TableErrorMessages:{tables}:{key}");
        }

        public static string GetEntityAlreadyExistsMessage(this IConfiguration configuration, Tables tables)
        {
            string tableError = GetTableErrorMessage(configuration, tables, "EntityExistsMessage");

            if (string.IsNullOrEmpty(tableError))
            {
                tableError = configuration["GlobalApplicationErrors:EntityExistsMessage"];
            }

            return $"{tables.ToString().SplitCamelCase()} {tableError}";
        }

        public static string GetEntityMarkedIsActiveMessage(this IConfiguration configuration, Tables tables)
        {
            return $"{tables.ToString().SplitCamelCase()} {GetTableErrorMessage(configuration, tables, "AlreadyNotActiveMessage")}";
        }
        #endregion

        #region Table OK Messages
        public static string GetTableOKMessage(this IConfiguration configuration, Tables tables, string key)
        {
            return GetValue(configuration, $"TableOKMessages:{tables}:{key}");
        }
        #endregion

        public static string GetCreatedAtDescription(this IConfiguration configuration, Tables tables, DateTime createdAt)
        {
            return $"{tables} {GetValue(configuration, "CreatedAtDescription")} {createdAt.ToShortDateString()}";
        }

        public static string GetIdsNotFoundMessage(this IConfiguration configuration, List<int> ids)
        {
            return $"{configuration["Ids"]} {string.Join(',', ids)} {configuration["GlobalApplicationErrors:EntityNotFoundMessage"]}";
        }
        #endregion
        #endregion

        #region Private Methods
        private static string GetValue(this IConfiguration configuration, string value)
        {
            return configuration[value];
        }

        private static string GetApplicationErrorMessage(this IConfiguration configuration, string message)
        {
            return GetValue(configuration, $"ApplicationErrors:{message}");
        }
        #endregion

        #region Enums
        public enum Tables
        {
            File,
            FootOption,
            Manufacturer,
            Model,
            Purchase,
            PurchaseMessage,
            PurchaseShoe,
            Role,
            Shoe,
            ShoeCollection,
            UserRole,
            User
        }
        #endregion
    }
}
