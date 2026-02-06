using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.App_Code.DataValidations
{
    public class NumberMustBeZero : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var httpContext = validationContext.GetService<IHttpContextAccessor>();

            if (httpContext is null)
            {
                throw new NullReferenceException(nameof(httpContext));
            }

            string method = httpContext.HttpContext.Request.Method;

            if (method != "POST" && method != "PUT")
            {
                return ValidationResult.Success;
            }

            if (value is not int)
            {
                return new ValidationResult($"{validationContext.DisplayName} value must be an integer.");
            }

            int intValue = int.Parse(value.ToString());

            if (intValue != 0)
            {
                return new ValidationResult($"{validationContext.DisplayName} value must be zero.");
            }

            return ValidationResult.Success;
        }
    }
}
