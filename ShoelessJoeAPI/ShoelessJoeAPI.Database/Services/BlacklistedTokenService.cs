using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Services
{
    /// <summary>
    /// A service class responsible for managing blacklisted access tokens. This service provides functionality to check if a given access token has been blacklisted, which is useful for implementing token revocation and enhancing security in the authentication system. The service interacts with the database context to query the blacklisted tokens stored in the database.
    /// </summary>
    /// <param name="context"></param>
    public class BlacklistedTokenService(ShoelessJoeDbContext context) : ServiceHelper(context), IBlacklistedTokenService
    {
        #region Public Methods
        public Task<bool> IsTokenBlacklistedAsync(string token)
        {
            return _context.BlacklistedAccessTokens.AnyAsync(t => t.AccessToken == token);
        }
        #endregion
    }
}
