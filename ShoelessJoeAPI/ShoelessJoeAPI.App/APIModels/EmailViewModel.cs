using ShoelessJoeAPI.App.App_Code.DataValidations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// EmailViewModel has a email property and validation to reduce code redundency
    /// </summary>
    public class EmailViewModel
    {
        #region Public Properties
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        [EmailValidation]
        public string Email { get; set; }
        #endregion
    }
}
