using System.Text.RegularExpressions;

namespace ShoelessJoeAPI.DataAccess.Extensions
{
    /// <summary>
    /// Provides extension methods for password hashing and verification using BCrypt.
    /// </summary>
    public static class PasswordExtension
    {
        #region Public Methods
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        public static bool PasswordMeetsRequirements(string password)
        {
#pragma warning disable
            return Regex.IsMatch(password, @"^(.{8,20}|[^0-9]*|[^A-Z])$");
#pragma warning enable
        }
        #endregion
    }
}
