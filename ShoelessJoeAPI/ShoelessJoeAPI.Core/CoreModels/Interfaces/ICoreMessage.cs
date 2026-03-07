namespace ShoelessJoeAPI.Core.CoreModels.Interfaces
{
    /// <summary>
    /// Interface for all core models that contain a message. Contains properties that are common to all models that contain a message.
    /// </summary>
    public interface ICoreMessage
    {
        #region Public Properties
        public string Message { get; set; }
        #endregion
    }
}
