using ShoelessJoeAPI.App.App_Code.DataValidations;

namespace ShoelessJoeAPI.App.APIModels.PostModels
{
    public class LoginViewModel : EmailViewModel
    {

        [ValueMustBeEmptyBasedOnAction([0])]
        [ShoelessJoeMaxLength]
        public string Password { get; set; }
    }
}
