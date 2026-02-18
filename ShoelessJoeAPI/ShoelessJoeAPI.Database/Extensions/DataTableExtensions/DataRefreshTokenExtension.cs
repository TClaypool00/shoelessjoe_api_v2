using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataRefreshTokenExtension
    {
        #region Public Methods
        public static async Task<RefreshToken> GetNewRefreshToken(this DbSet<RefreshToken> refreshTokens, int userId, int refreshTokenLength)
        {
            string token;
            bool tokenExists;

            while (true)
            {
                token = GenerateRefreshToken(refreshTokenLength);
                tokenExists = await refreshTokens.AnyAsync(rt => rt.Token == token);

                if (!tokenExists)
                {
                    break;
                }
            }

            return new RefreshToken
            {
                Token = token,
                DateCreated = DateTime.UtcNow,
                UserId = userId
            };
        }
        #endregion

        #region Private Methods
        private static string GenerateRefreshToken(int refreshTokenLength)
        {
            var randomNumber = new byte[refreshTokenLength];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
        #endregion
    }
}
