using Microsoft.Extensions.Configuration;

namespace ShoelessJoeAPI.DataAccess.Extensions
{
    /// <summary>
    /// Extension methods for creating activity messages related to changes in the system, such as updates to properties or user role modifications.
    /// </summary>
    public static class ChangesExtension
    {
        #region Public Methods
        public static string CreateActvityMessage(this IConfiguration configuration, string nameOfProperty, object oldValue, object newValue)
        {
            try
            {
                string[] updateArray = configuration.GetSection("Changes:Updates").Get<string[]>();

                return $"{nameOfProperty} {updateArray[0]} {oldValue} {updateArray[1]} {newValue}{updateArray[2]}";
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static string CreateUserRoleAddMessage(this IConfiguration configuration, object value)
        {
            return CreateUserRoleActivityMessage(configuration, "RoleAdded", value);
        }

        public static string CreateUserRoleRemoveMessage(this IConfiguration configuration, object value)
        {
            return CreateUserRoleActivityMessage(configuration, "RoleRemoved", value);
        }

        public static string GetPasswordHasbeenChangedMessage(this IConfiguration configuration)
        {
            return configuration["Changes:PasswordChange:PasswordUpdated"];
        }
        #endregion

        #region Private Methods
        private static string CreateUserRoleActivityMessage(this IConfiguration configuration, string option, object value)
        {
            try
            {
                string[] updateArray = configuration.GetSection($"Changes:UserRole:{option}").Get<string[]>();
                return $"{updateArray[0]} {value} {updateArray[1]}";
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
