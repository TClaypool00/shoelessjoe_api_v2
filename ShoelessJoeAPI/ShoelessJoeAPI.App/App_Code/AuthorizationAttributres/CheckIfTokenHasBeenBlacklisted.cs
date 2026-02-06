using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;

namespace ShoelessJoeAPI.App.App_Code.AuthorizationAttributres
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = true)]
    public class CheckIfTokenHasBeenBlacklisted : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            bool allowAnonymous = context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any();

            if (!allowAnonymous)
            {
                var configuration = context.HttpContext.RequestServices.GetService<IConfiguration>() ?? throw new Exception();
                var blacklistedTokenService = context.HttpContext.RequestServices.GetService<IBlacklistedTokenService>() ?? throw new Exception();
                string token = context.HttpContext.GetToken();


                if (await blacklistedTokenService.IsTokenBlacklistedAsync(token))
                {
                    context.Result = new ObjectResult(new ResponseViewModel(configuration.GetInvalidTokenMessage(), StatusCodes.Status400BadRequest)
                    {
                        StatusCode = StatusCodes.Status400BadRequest
                    });
                }
            }
        }
    }
}
