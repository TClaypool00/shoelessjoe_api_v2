using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ShoelessJoeAPI.App.App_Code.AuthorizationAttributres
{

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = true)]
    public class AllowExpiredTokenAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var configuration = context.HttpContext.RequestServices.GetService<IConfiguration>() ?? throw new InvalidOperationException();

            string token = context.HttpContext.GetToken() ?? throw new ShoelessJoeUnauthroized(configuration.GetUnauthorizedMessage());

            var tokenHandler = new JwtSecurityTokenHandler();
            var validateParameters = JWTExtension.GetValidationParameters(configuration);

            try
            {
                tokenHandler.ValidateToken(token, validateParameters, out SecurityToken validatedToken);


                if (validatedToken is not JwtSecurityToken jwtSecuirtyToken || !jwtSecuirtyToken.ValidToken())
                {
                    throw new ShoelessJoeApplicationException(configuration.GetInvalidTokenMessage());
                }

                return;
            }
            catch (SecurityTokenExpiredException)
            {
                // Token is expired, but we allow it
                return;
            }
        }
    }
}
