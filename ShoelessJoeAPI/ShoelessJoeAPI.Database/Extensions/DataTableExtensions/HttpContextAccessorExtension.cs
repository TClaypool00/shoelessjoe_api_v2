using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for IHttpContextAccessor to retrieve user information and check user roles.
    /// </summary>
    public static class HttpContextAccessorExtension
    {
        #region Public Methods
        public static int GetUserId(this IHttpContextAccessor httpContextAccessor)
        {
            return int.Parse(httpContextAccessor.HttpContext.User.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value);
        }

        public static int GetUserId(this IEnumerable<Claim> claims)
        {
            return int.Parse(claims
                .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value);
        }

        public static bool IdMatchesUserId(this IHttpContextAccessor httpContextAccessor, int userId, bool isAdmin)
        {
            return isAdmin || (IdMatchesUserId(httpContextAccessor, userId));
        }

        public static bool IdMatchesUserId(this IHttpContextAccessor httpContextAccessor, int userId)
        {
            return httpContextAccessor.GetUserId() == userId;
        }

        public static bool IsAdmin(this ClaimsPrincipal user)
        {
            return user.IsInRole("Admin");
        }

        public static string GetToken(this HttpContext httpContext)
        {
            string token = httpContext.Request.Headers.Authorization.FirstOrDefault();

            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            if (token.StartsWith("Bearer "))
            {
                token = token["Bearer ".Length..].Trim();
            }

            return token;
        }
        #endregion
    }
}
