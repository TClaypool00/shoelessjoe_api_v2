using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels.PostModels
{
    public class RegisterViewModel : ApiUser
    {
        #region Public Properties
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        #endregion
    }
}
