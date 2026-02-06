using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Services
{
    public class BlacklistedTokenService(ShoelessJoeDbContext context) : ServiceHelper(context), IBlacklistedTokenService
    {
        public Task<bool> IsTokenBlacklistedAsync(string token)
        {
            return _context.BlacklistedAccessTokens.AnyAsync(t => t.AccessToken == token);
        }
    }
}
