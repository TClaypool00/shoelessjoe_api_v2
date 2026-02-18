using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Services
{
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
