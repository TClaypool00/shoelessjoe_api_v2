using System.Security.Claims;

namespace ShoelessJoeAPI.DataAccess.Extensions
{
    /// <summary>
    /// Extension methods for the Claim class.
    /// </summary>
    public static class ClaimExtension
    {
        #region Public Methods
        public static DateTime? GetLastUpdatedClaim(this IEnumerable<Claim> claims)
        {
            if (claims == null || !claims.Any())
            {
                return null;
            }

            var claim = claims.FirstOrDefault(c => c.Type == "LastUpdated");

            if (claim == null || claim.Value == string.Empty)
            {
                return null;
            }

            return DateTime.Parse(claim.Value);
        }
        #endregion
    }
}
