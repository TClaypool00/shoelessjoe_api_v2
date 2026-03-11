namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// Model to check is user is active and token is blacklisted
    /// </summary>
    public class CoreUserIsValid
    {
        #region Public Properties
        public bool TokenIsBlacklisted { get; set; }
        public bool UserIsActive { get; set; }
        #endregion
    }
}
