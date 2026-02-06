using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IUserService : IServiceHelper<CoreUser>
    {
        public Task<CoreUser> LoginAsync(CoreUser user);
        public Task<Tuple<string, string>> RefreshAccessToken(string accessToken, string refreshToken);
        public Task<string> LogoutAsync(string accessToken, string refreshToken);
        public Task<string> ChangePasswordAsync(int id, string oldPassword, string newPassword);
        public Task<string> ChangePasswordAsync(string token, string oldPassword, string newPassword);
        public Task<string> SubmitChangePasswordRequestAsync(string email);

        public string UnAuthorizeMessage { get; }
    }
}
