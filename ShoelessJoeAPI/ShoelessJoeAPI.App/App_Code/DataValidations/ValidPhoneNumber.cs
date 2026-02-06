using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.App_Code.DataValidations
{
    public class ValidPhoneNumber : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is not string)
            {
                return new ValidationResult("Invalid phone number format.");
            }

            string phoneNumber = value as string;

            if (!phoneNumber.All(char.IsDigit))
            {
                return new ValidationResult($"{validationContext.DisplayName} must be exactly 10 digits.");
            }

            return ValidationResult.Success;
        }
    }
}
