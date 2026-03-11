using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for User Service. Contains methods for user authentication and management.
    /// </summary>
    public interface IUserService : IServiceHelper<CoreUser>
    {
        #region Public Methods
        #region Async Methods
        public Task<CoreUser> LoginAsync(CoreUser user);
        public Task<Tuple<string, string>> RefreshAccessToken(string accessToken, string refreshToken);
        public Task<string> LogoutAsync(string accessToken, string refreshToken);
        public Task<string> ChangePasswordAsync(int id, string oldPassword, string newPassword);
        public Task<string> ChangePasswordAsync(string token, string oldPassword, string newPassword);
        public Task<string> SubmitChangePasswordRequestAsync(string email);
        public Task<CoreUserIsValid> UserIsValid(string token);
        #endregion

        public string UnAuthorizeMessage { get; }
        #endregion
    }
}
