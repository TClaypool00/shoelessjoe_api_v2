namespace ShoelessJoeAPI.Core.IServices
{
    public interface IServiceHelper<T>
    {
        #region Methods
        public Task<List<T>> GetAllAsync(int? index = null);
        public Task<List<T>> GetAllAsync(int? index = null, string search = null);
        public Task<T> GetByIdAsync(int id);
        public Task<T> CreateAsync(T entity);
        public Task<T> UpdateAsync(T entity);
        public Task<bool> ExistsByIdAsync(int id);
        #endregion

        #region Properties
        public string NoEntitiesFoundMessage { get; }
        public string EntityNotFoundMessage { get; }
        public string EntityCreatedMessage { get; }
        public string EntityUpdatedMessage { get; }
        #endregion
    }
}
