using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.App_Code.DataValidations
{
    public class EmailValidation : ValidationAttribute
    {
        private readonly EmailAddressAttribute _emailAddressAttribute;
        private bool _isValid;

        public EmailValidation()
        {
            _emailAddressAttribute = new EmailAddressAttribute();
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            _isValid = _emailAddressAttribute.IsValid(value);

            if (_isValid)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult($"'{value}' is not a valid email address.");
        }
    }
}
