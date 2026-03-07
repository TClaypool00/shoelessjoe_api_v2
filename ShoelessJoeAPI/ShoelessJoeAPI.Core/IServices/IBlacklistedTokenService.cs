namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Blacklisted Token Service. Contains methods for managing blacklisted tokens.
    /// </summary>
    public interface IBlacklistedTokenService
    {
        #region Public Methods
        public Task<bool> IsTokenBlacklistedAsync(string token);
        #endregion
    }
}
