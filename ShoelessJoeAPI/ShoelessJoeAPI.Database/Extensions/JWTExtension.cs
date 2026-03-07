using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace ShoelessJoeAPI.DataAccess.Extensions
{
    /// <summary>
    /// Extension methods for retrieving JWT configuration values from the IConfiguration instance and validating JWT tokens.
    /// </summary>
    public static class JWTExtension
    {
        #region Public Methods
        public static int GetTokenExpiryMinutes(this IConfiguration configuration)
        {
            return int.Parse(configuration["JWT:ExpirationInMinutes"]);
        }

        public static string GetIssuer(this IConfiguration configuration)
        {
            return configuration["JWT:Issuer"];
        }

        public static string GetAudience(this IConfiguration configuration)
        {
            return configuration["JWT:Audience"];
        }

        public static int GetRefreshTokenExpirationInDays(this IConfiguration configuration)
        {
            return int.Parse(configuration["JWT:RefreshTokenExpirationInDays"]);
        }

        public static int GetRefreshTokenLength(this IConfiguration configuration)
        {
            return int.Parse(configuration["JWT:RefreshTokenLength"]);
        }

        public static byte[] GetSecretKeyByte(this IConfiguration configuration)
        {
            return Encoding.ASCII.GetBytes(configuration["JWT:SecretKey"]);
        }

        public static string GetJWTErrorMessage(this IConfiguration configuration, string key)
        {
            return configuration[$"JWT:Errors:{key}"];
        }

        public static string GetInvalidTokenMessage(this IConfiguration configuration)
        {
            return GetJWTErrorMessage(configuration, "InvalidTokenMessage");
        }

        public static TokenValidationParameters GetValidationParameters(IConfiguration configuration, bool validateLifetime)
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidIssuer = configuration.GetIssuer(),
                ValidAudience = configuration.GetAudience(),
                IssuerSigningKey = new SymmetricSecurityKey(configuration.GetSecretKeyByte()),
                ValidateIssuerSigningKey = true,
                ValidateLifetime = validateLifetime,
            };
        }

        public static TokenValidationParameters GetValidationParameters(IConfiguration configuration)
        {
            return GetValidationParameters(configuration, true);
        }

        public static bool ValidToken(this JwtSecurityToken jwtSecurityToken)
        {
            return jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase);
        }
        #endregion
    }
}
