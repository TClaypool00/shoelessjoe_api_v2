using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions
{
    /// <summary>
    /// Extension methods for retrieving Swagger configuration values from the IConfiguration instance.
    /// </summary>
    public static class SwaggerExtension
    {
        #region Public Methods
        public static string GetSwaggerValue(this IConfiguration configuration, string key)
        {
            return configuration[$"Swagger:{key}"];
        }
        #endregion
    }
}
