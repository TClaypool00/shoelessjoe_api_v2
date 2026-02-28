namespace ShoelessJoeAPI.Core.IServices
{
    public interface IServiceHelper<T>
    {
        #region Public Methods
        public Task<List<T>> GetAllAsync(int? index = null);
        public Task<List<T>> GetAllAsync(int? index = null, string search = null);
        //TODO: Add DateCreated parameter to method below V
        public Task<List<T>> GetAllAsync(int? index = null, string search = null, bool? isActive = null);
        public Task<T> GetByIdAsync(int id);
        public Task<T> CreateAsync(T entity);
        public Task<T> UpdateAsync(T entity);
        #endregion
    }
}
