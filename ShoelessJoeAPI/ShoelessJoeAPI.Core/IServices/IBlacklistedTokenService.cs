namespace ShoelessJoeAPI.Core.IServices
{
    public interface IBlacklistedTokenService
    {
        public Task<bool> IsTokenBlacklistedAsync(string token);
    }
}
