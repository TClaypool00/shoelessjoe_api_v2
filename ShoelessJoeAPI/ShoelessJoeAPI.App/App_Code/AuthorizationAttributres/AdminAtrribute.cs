using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;

namespace ShoelessJoeAPI.App.App_Code.AuthorizationAttributres
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = true)]
    public class AdminAtrribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var configuration = context.HttpContext.RequestServices.GetService<IConfiguration>() ?? throw new Exception();

            if (!context.HttpContext.User.IsAdmin())
            {
                context.Result = new ObjectResult(new ResponseViewModel(configuration.GetUnauthorizedMessage(), StatusCodes.Status403Forbidden))
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}
