using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.DataAccess.CustomExceptions;

namespace ShoelessJoeAPI.App.App_Code.Middlewares
{
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (ShoelessJoeNotFound ex)
            {
                logger.LogError($"Not Found Error: {ex}");
                await HandleExceptionAsync(httpContext, ex, StatusCodes.Status404NotFound);
            }
            catch (ShoelessJoeUnauthroized ex)
            {
                logger.LogError($"Unauthorized Error: {ex}");
                await HandleExceptionAsync(httpContext, ex, StatusCodes.Status401Unauthorized);
            }
            catch (ApplicationException ex)
            {
                logger.LogError($"Application Error: {ex}");
                await HandleExceptionAsync(httpContext, ex, StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                logger.LogError($"Something went wrong: {ex}");
                await HandleExceptionAsync(httpContext, ex, StatusCodes.Status500InternalServerError);
            }
        }
        private static Task HandleExceptionAsync(HttpContext context, Exception exception, int statusCode)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            //TODO: Write exception to a log file

            string message;

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                message = "Something went wrong on our end. We apologize and will fix this issue right away";
            }
            else
            {
                message = exception.Message;
            }

            var response = new ResponseViewModel(message, statusCode);

            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
