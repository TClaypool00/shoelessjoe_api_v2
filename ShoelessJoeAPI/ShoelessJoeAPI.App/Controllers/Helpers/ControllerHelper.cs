using Microsoft.AspNetCore.Mvc;

namespace ShoelessJoeAPI.App.Controllers.Helpers
{
    public abstract class ControllerHelper : Controller
    {
        protected List<string> GetErrors()
        {
            var errors = new List<string>();

            foreach (var modelState in ModelState.Values)
            {
                for (int i = 0; i < modelState.Errors.Count; i++)
                {
                    errors.Add(modelState.Errors[i].ErrorMessage);
                }
            }

            return errors;
        }
    }
}
