using ShoelessJoeAPI.App.APIModels.Interfaces;
using ShoelessJoeAPI.App.APIModels.PostModels;
using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// UserViewModel represents a User. It contains properties for the User's first name, last name, email, phone number, whether it is active, the date it was created. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application to reduce code redundency.
    /// </summary>
    public class UserViewModel : LoginViewModel, IRefreshToken, ICoreModel, ICoreMessage
    {
        #region Public Properties
        [Display(Name = "User Id")]
        [NumberMustBeZero]
        public int UserId { get; set; }

        [Display(Name = "First Name")]
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string LastName { get; set; }

        [Display(Name = "Phone Number")]
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength(10)]
        [ValidPhoneNumber]
        public string PhoneNumber { get; set; }

        public string PhoneNumberDisplay
        {
            get
            {
                if (string.IsNullOrEmpty(PhoneNumber))
                {
                    return null;
                }

                if (PhoneNumber.Length != 10)
                {
                    return PhoneNumber;
                }

                return $"({PhoneNumber[..3]}) {PhoneNumber.Substring(3, 3)}-{PhoneNumber.Substring(6, 4)}";
            }
        }

        [ValueMustBeEmptyBasedOnAction]
        public string Token { get; set; }

        [Display(Name = "Refresh Token")]
        [ValueMustBeEmptyBasedOnAction]
        public string RefreshToken { get; set; }

        [ValueMustBeEmptyBasedOnAction([0])]
        public List<RoleViewModel> Roles { get; set; }

        public List<string> RolesDisplay
        {
            get
            {
                if (Roles == null || Roles.Count == 0)
                {
                    return null;
                }
                return [.. Roles.Where(r => r.Selected).Select(r => r.RoleName)];
            }
        }

        public bool IsActive {  get; set; }
        public DateTime DateCreated {  get; set; }
        public string Message {  get; set; }
        #endregion
    }
}
