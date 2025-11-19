using Domain.Exceptionss;
using Shared.ErrorsMiddleWare;
using System.Linq.Expressions;

namespace RouteDemo.MiddleWare
{
    public class ExceptionHandlerMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleWare> _logger;

        public ExceptionHandlerMiddleWare(RequestDelegate next, ILogger<ExceptionHandlerMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);

                if (context.Response.StatusCode == StatusCodes.Status404NotFound && !context.Response.HasStarted)
                {
                    await HandleNotFoundEndpoint(context);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var error = new ErrorToReturn
            {
                Message = ex.Message
            };

            context.Response.ContentType = "application/json";

            error.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                UnAuthorizedException => StatusCodes.Status401Unauthorized,
                BadRequestException badRequest => GetBadRequestError(badRequest, error),
                _ => StatusCodes.Status500InternalServerError
            };

            context.Response.StatusCode = error.StatusCode;

            await context.Response.WriteAsJsonAsync(error);
        }

        private static int GetBadRequestError(BadRequestException badRequest, ErrorToReturn error)
        {
            error.Errors = badRequest.Errors;
            return StatusCodes.Status400BadRequest;
        }

        private static async Task HandleNotFoundEndpoint(HttpContext context)
        {
            var error = new ErrorToReturn
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = $"The endpoint '{context.Request.Path}' is not found"
            };

            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(error);
        }
    }
}
