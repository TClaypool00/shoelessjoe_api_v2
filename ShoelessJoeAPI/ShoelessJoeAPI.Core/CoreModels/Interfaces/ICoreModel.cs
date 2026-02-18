namespace ShoelessJoeAPI.Core.CoreModels.Interfaces
{
    public interface ICoreModel
    {
        #region Public Properties
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        #endregion
    }
}
