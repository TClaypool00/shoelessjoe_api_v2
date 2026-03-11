using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;

namespace ShoelessJoeAPI.App.App_Code.AuthorizationAttributres
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = true)]
    public class UserIsValid : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            bool allowAnonymous = context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any();

            if (!allowAnonymous)
            {
                var configuration = context.HttpContext.RequestServices.GetService<IConfiguration>() ?? throw new Exception();
                var userService = context.HttpContext.RequestServices.GetService<IUserService>() ?? throw new Exception();
                var model = await userService.UserIsValid(context.HttpContext.GetToken());
                string message = null;

                if (!model.UserIsActive)
                {
                    message = configuration.GetUserIsNotActiveMessage();
                }

                if (string.IsNullOrEmpty(message) && model.TokenIsBlacklisted)
                {
                    message = configuration.GetInvalidTokenMessage();
                }


                if (!string.IsNullOrEmpty(message))
                {
                    context.Result = new ObjectResult(new ResponseViewModel(message, StatusCodes.Status400BadRequest)
                    {
                        StatusCode = StatusCodes.Status400BadRequest
                    });
                }
            }
        }
    }
}
