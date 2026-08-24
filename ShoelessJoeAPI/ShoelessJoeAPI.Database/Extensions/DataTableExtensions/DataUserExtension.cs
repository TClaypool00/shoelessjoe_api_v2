using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the User table including expressions and any commonly used queries.
    /// </summary>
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

            string normalizedPhoneNumber = phoneNumber.NormalizeForComparison();

            if (id.HasValue)
            {
                return users.AnyAsync(x => x.PhoneNumber.NormalizeForComparison() == normalizedPhoneNumber && x.UserId != id.Value);
            }

            return users.AnyAsync(x => x.PhoneNumber.NormalizeForComparison() == normalizedPhoneNumber);
        }

        public static Task<bool> ExistsByEmail(this DbSet<User> users, string email, int? id = null)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentNullException(nameof(email));
            }

            string normalizedEmail = email.NormalizeForComparison();

            if (id.HasValue)
            {
                return users.AnyAsync(x => x.Email.NormalizeForComparison() == normalizedEmail && x.UserId != id.Value);
            }

            return users.AnyAsync(x => x.Email.NormalizeForComparison() == normalizedEmail);
        }

        public static Task<int> GetUserIdByEmailAsync(this DbSet<User> users, string email)
        {
            string normalizedEmail = email.NormalizeForComparison();

            return users
                .Where(b => b.Email.NormalizeForComparison() == normalizedEmail)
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
