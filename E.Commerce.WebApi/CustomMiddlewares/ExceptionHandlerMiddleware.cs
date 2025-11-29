using E.Commerce.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace E.Commerce.WebApi.CustomMiddlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExceptionHandlerMiddleware> logger;

        public ExceptionHandlerMiddleware(RequestDelegate Next , ILogger<ExceptionHandlerMiddleware> logger)
        {
            next = Next;
            this.logger = logger;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next.Invoke(httpContext);
                await HandleNotFoundAsync(httpContext);
            }
            catch (Exception ex)
            {
                //Logging
                //Console.WriteLine(ex.Message);
                logger.LogError(ex, "Something Went Wrong");

                // Return Custome Error Response
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                var Problem = new ProblemDetails()
                {
                    Title = "An UnExpected Error Occured",
                    Detail = ex.Message,
                    Instance = httpContext.Request.Path,
                    Status = ex switch
                    {
                        NotFoundException => StatusCodes.Status404NotFound,
                        _=> StatusCodes.Status500InternalServerError,
                    }
                };
                httpContext.Response.StatusCode = Problem.Status.Value ; 
                await httpContext.Response.WriteAsJsonAsync(Problem);
            }

        }

        private static async Task HandleNotFoundAsync(HttpContext httpContext)
        {
            if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound&&!httpContext.Response.HasStarted)
            {
                var Problem = new ProblemDetails()
                {
                    Title = "Error Will Processing The Http Request - Endpoint Not Found",
                    Detail = $"Endpoint {httpContext.Request.Path} Not Found ",
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = httpContext.Request.Path
                };
                await httpContext.Response.WriteAsJsonAsync(Problem);
            }
        }
    }
}
