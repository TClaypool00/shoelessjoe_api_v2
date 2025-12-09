using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataUserExtension
    {
        #region Public Methods
        public static Task<User> GetUserById(this DbSet<User> users, int id)
        {
            return users
                .Select(GetExpression())
                .FirstOrDefaultAsync(a => a.UserId == id);
        }

        public static Expression<Func<User, User>> GetExpression()
        {
            return a => new User
            {
                UserId = a.UserId,
                FirstName = a.FirstName,
                LastName = a.LastName,
                Email = a.Email,
                PhoneNumber = a.PhoneNumber
            };
        }
        #endregion
    }
}
