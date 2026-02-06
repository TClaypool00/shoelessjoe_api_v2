using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.App_Code.DataValidations
{
    public class ValueMustBeEmptyBasedOnAction : ValidationAttribute
    {
        private readonly List<string> _actionsRequiringEmptyValue = ["create", "update"];
        private readonly int[] _acceptableIndexes;

        public ValueMustBeEmptyBasedOnAction()
        {

        }

        public ValueMustBeEmptyBasedOnAction(int[] acceptableIndexes)
        {
            if (acceptableIndexes is not null && acceptableIndexes.Length > 0)
            {
                _acceptableIndexes = acceptableIndexes;

                var newList = new List<string>();

                for (int i = 0; i < _acceptableIndexes.Length; i++)
                {
                    int index = _acceptableIndexes[i];

                    if (index >= 0 && index < _actionsRequiringEmptyValue.Count)
                    {
                        newList.Add(_actionsRequiringEmptyValue[index]);
                    }
                }

                _actionsRequiringEmptyValue = newList;  
            }
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var httpContextAccessor = validationContext.GetService<IHttpContextAccessor>();

            if (httpContextAccessor is null)
            {
                throw new NullReferenceException(nameof(httpContextAccessor));
            }

            var request = httpContextAccessor?.HttpContext?.Request;

            if (request is null)
            {
                throw new NullReferenceException(nameof(request));
            }

            string method = request.Method;

            if (method != "POST" && method != "PUT")
            {
                return ValidationResult.Success;
            }

            if (httpContextAccessor.HttpContext.User.Identity.IsAuthenticated && httpContextAccessor.HttpContext.User.IsAdmin())
            {
                return ValidationResult.Success;
            }

            string stringValue = value as string ?? null;

            string controller = request?.RouteValues["controller"].ToString().ToLower() ?? string.Empty;
            string action = request?.RouteValues["action"].ToString().ToLower() ?? string.Empty;

            if ((!string.IsNullOrEmpty(stringValue) || (value is not string && value is not null)) && _actionsRequiringEmptyValue.Contains(action) && controller == "users")
            {
                return new ValidationResult($"{validationContext.DisplayName} must be empty for this request.");
            }

            return ValidationResult.Success;
        }
    }
}
