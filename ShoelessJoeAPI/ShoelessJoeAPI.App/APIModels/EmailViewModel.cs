using ShoelessJoeAPI.App.App_Code.DataValidations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class EmailViewModel
    {
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        [EmailValidation]
        public string Email { get; set; }
    }
}
