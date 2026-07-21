using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.App_Code.DataValidations
{
    public class ShoelessJoeRequired : RequiredAttribute
    {
        private readonly bool _requiredOnlyOnCreate;

        public ShoelessJoeRequired()
        {
            _requiredOnlyOnCreate = false;
        }

        public ShoelessJoeRequired(bool requireOnlyOnCreate)
        {
            _requiredOnlyOnCreate = requireOnlyOnCreate;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ErrorMessage = $"{validationContext.DisplayName} is a required field.";

            if (_requiredOnlyOnCreate)
            {
                var httpContext = validationContext.GetService<IHttpContextAccessor>();

                if (httpContext is null)
                {
                    throw new NullReferenceException(nameof(httpContext));
                }

                string method = httpContext.HttpContext.Request.Method;

                if (method == "POST")
                {
                    return base.IsValid(value, validationContext);
                }
                else
                {
                    return ValidationResult.Success;
                }
            }
            else
            {
                return base.IsValid(value, validationContext);
            }
        }
    }
}
