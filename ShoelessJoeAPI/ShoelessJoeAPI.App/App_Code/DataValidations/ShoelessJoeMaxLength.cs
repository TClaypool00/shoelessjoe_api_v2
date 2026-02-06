using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.App_Code.DataValidations
{
    public class ShoelessJoeMaxLength : MaxLengthAttribute
    {
        public ShoelessJoeMaxLength() : base(255)
        {
            
        }

        public ShoelessJoeMaxLength(int length) : base(length)
        {
            
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ErrorMessage = $"{validationContext.DisplayName} exceeds maximum length of {Length} characters.";

            return base.IsValid(value, validationContext);
        }
    }
}
