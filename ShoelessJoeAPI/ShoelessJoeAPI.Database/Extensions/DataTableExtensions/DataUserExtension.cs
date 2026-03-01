using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataUserExtension
    {
        #region Public Methods
        #region Extension Methods
        public static Task<User> GetUserById(this DbSet<User> users, int id)
        {
            return users
                .Select(GetExpression())
                .FirstOrDefaultAsync(a => a.UserId == id);
        }

        public static async Task<DateTime?> GetLastUpdateDateAsync(this DbSet<Activity> activities, int id)
        {
            DateTime? date = await activities
                .Where(a => a.UserId == id)
                .OrderByDescending(b => b.CreatedAt)
                .Select(c => c.CreatedAt)
                .FirstOrDefaultAsync();

            return date;
        }

        public static Task<bool> ExistsByIdAsync(this DbSet<User> users, int id)
        {
            return users.AnyAsync(x => x.UserId == id);
        }

        public static Task<bool> ExistsByPhoneNumber(this DbSet<User> users, string phoneNumber, int? id = null)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                throw new ArgumentNullException(nameof(phoneNumber));
            }

            if (id.HasValue)
            {
#pragma warning disable
                return users.AnyAsync(x => x.PhoneNumber.ToLower() == phoneNumber.ToLower() && x.UserId != id.Value);
#pragma warning enable
            }

#pragma warning disable
            return users.AnyAsync(x => x.PhoneNumber.ToLower() == phoneNumber.ToLower());
        }

        public static Task<bool> ExistsByEmail(this DbSet<User> users, string email, int? id = null)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentNullException(nameof(email));
            }

            if (id.HasValue)
            {
#pragma warning disable
                return users.AnyAsync(x => x.Email.ToLower() == email.ToLower() && x.UserId != id.Value);
#pragma warning enable
            }

#pragma warning disable
            return users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
#pragma warning enable
        }

        public static Task<int> GetUserIdByEmailAsync(this DbSet<User> users, string email)
        {
            return users
                .Where(b => b.Email.ToLower().Trim() == email.ToLower().Trim())
                .Select(a => a.UserId)
                .FirstOrDefaultAsync();
        }

        public static Task<string> GetFullNameByUserId(this DbSet<User> users, int id)
        {
            return users
                .Where(a => a.UserId == id)
                .Select(a => $"{a.FirstName} {a.LastName}")
                .FirstOrDefaultAsync();
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<User> users, int id)
        {
            return users
                .Where(a => a.UserId == id)
                .Select(a => a.DateCreated)
                .FirstOrDefaultAsync();
        }
        #endregion

        #region Passord Methods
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
            return Regex.IsMatch(password, @"^(.{8,20}|[^0-9]*|[^A-Z])$");
        }
        #endregion

        #region Expression Methods
        public static Expression<Func<User, User>> GetMultiExpression()
        {
            return a => new User
            {
                UserId = a.UserId,
                FirstName = a.FirstName,
                LastName = a.LastName,
            };
        }

        public static Expression<Func<User, User>> GetExpression()
        {
            return a => new User
            {
                UserId = a.UserId,
                FirstName = a.FirstName,
                LastName = a.LastName,
                Email = a.Email,
                PhoneNumber = a.PhoneNumber,
            };
        }

        public static Expression<Func<User, User>> GetLoginExpression(DateTime? lastUpdated)
        {
            return a => new User
            {
                UserId = a.UserId,
                FirstName = a.FirstName,
                LastName = a.LastName,
                Email = a.Email,
                Password = a.Password,
                PhoneNumber = a.PhoneNumber,
                LastUpdated = lastUpdated != null ? lastUpdated : a.Activities.OrderByDescending(b => b.CreatedAt).Select(c => c.CreatedAt).FirstOrDefault(),
                RoleNames = a.UserRoles.Select(ur => ur.Role.RoleName).ToList()
            };
        }

        public static Expression<Func<User, User>> GetLoginExpression()
        {
            return GetLoginExpression(null);
        }
        #endregion
        #endregion
    }
}
