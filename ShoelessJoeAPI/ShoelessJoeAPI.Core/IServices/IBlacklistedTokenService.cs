namespace ShoelessJoeAPI.Core.IServices
{
    public interface IBlacklistedTokenService
    {
        #region Public Methods
        public Task<bool> IsTokenBlacklistedAsync(string token);
        #endregion
    }
}
