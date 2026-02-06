namespace ShoelessJoeAPI.App.APIModels.Interfaces
{
    public interface IRefreshToken
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}
