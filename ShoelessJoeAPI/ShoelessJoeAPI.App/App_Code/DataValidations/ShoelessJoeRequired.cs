using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.App_Code.DataValidations
{
    public class ShoelessJoeRequired : RequiredAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ErrorMessage = $"{validationContext.DisplayName} is a required field.";

            return base.IsValid(value, validationContext);
        }
    }
}
