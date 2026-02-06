using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions
{
    public static class SwaggerExtension
    {
        public static string GetSwaggerValue(this IConfiguration configuration, string key)
        {
            return configuration[$"Swagger:{key}"];
        }
    }
}
