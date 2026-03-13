namespace ShoelessJoeAPI.Core.IServices
{
    public interface IIncludeDropDownsService<T> where T : class
    {
        #region Public Methods
        public Task<T> GetByIdAsync(int id, bool? includeDropDowns = null);
        #endregion
    }
}
