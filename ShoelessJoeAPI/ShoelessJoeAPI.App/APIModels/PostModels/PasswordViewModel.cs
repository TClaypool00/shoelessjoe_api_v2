using ShoelessJoeAPI.App.App_Code.DataValidations;

namespace ShoelessJoeAPI.App.APIModels.PostModels
{
    public class PasswordViewModel
    {
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string CurrentPassword { get; set; }

        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string NewPassword { get; set; }

        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string ConfirmPassword { get; set; }
    }
}
