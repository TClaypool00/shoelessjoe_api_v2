namespace ShoelessJoeAPI.Core.CoreModels.Interfaces
{
    /// <summary>
    /// Interface for all core models. Contains properties that are common to all models.
    /// </summary>
    public interface ICoreModel
    {
        #region Public Properties
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        #endregion
    }
}
