using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Service Helper. Contains common methods for all services.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IServiceHelper<T> where T : class
    {
        #region Public Methods
        public Task<Tuple<List<T>, List<int>>> GetAllAsync(BaseParameters parameters);
        public Task<T> GetByIdAsync(int id);
        public Task<T> CreateAsync(T entity);
        public Task<T> UpdateAsync(T entity);
        public Task<string> DeleteAsync(int id);
        #endregion
    }
}
