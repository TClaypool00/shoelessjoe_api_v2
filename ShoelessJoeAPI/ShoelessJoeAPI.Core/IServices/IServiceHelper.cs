namespace ShoelessJoeAPI.Core.IServices
{
    public interface IServiceHelper<T>
    {
        #region Public Methods
        public Task<List<T>> GetAllAsync(int? index = null);
        public Task<List<T>> GetAllAsync(int? index = null, string search = null);
        public Task<List<T>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null);
        public Task<T> GetByIdAsync(int id);
        public Task<T> CreateAsync(T entity);
        public Task<T> UpdateAsync(T entity);
        #endregion
    }
}
