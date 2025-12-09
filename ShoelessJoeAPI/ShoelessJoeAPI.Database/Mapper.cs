using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess
{
    /// <summary>
    /// Maps database entities to core models and vice versa.
    /// Database mapping first -> core mapping second.
    /// </summary>
    public static class Mapper
    {
        #region Users
        public static User MapUser(CoreUser user)
        {
            return new User
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password,
                PhoneNumber = user.PhoneNumber,
            };
        }

        public static CoreUser MapUser(User user)
        {
            return new CoreUser
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password,
                PhoneNumber = user.PhoneNumber,
            };
        }
        #endregion
    }
}
