namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Service Helper. Contains common methods for all services.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IServiceHelper<T> where T : class
    {
        #region Public Methods
        public Task<List<T>> GetAllAsync(int? index = null);
        public Task<List<T>> GetAllAsync(int? index = null, string search = null);
        public Task<List<T>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null);
        public Task<T> GetByIdAsync(int id);
        public Task<T> CreateAsync(T entity);
        public Task<T> UpdateAsync(T entity);
        public Task<string> DeleteAsync(int id);
        #endregion
    }
}
