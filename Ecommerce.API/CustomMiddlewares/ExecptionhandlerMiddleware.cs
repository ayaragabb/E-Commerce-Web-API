using ECommerce.Services.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace Ecommerce.API.CustomMiddlewares
{
    public class ExecptionhandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExecptionhandlerMiddleware> _logger;

        public ExecptionhandlerMiddleware(RequestDelegate next,ILogger<ExecptionhandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync (HttpContext httpcontext)
        {
            try
            {
                await _next.Invoke(httpcontext);

                if (httpcontext.Response.StatusCode == StatusCodes.Status404NotFound&&!httpcontext.Response.HasStarted)
                {
                    var problem = new ProblemDetails()
                    {
                        Title = "Error Will Processing HTTP Request -End Point Not Found",
                        Status = StatusCodes.Status404NotFound,
                        Detail = $"End Point {httpcontext.Request.Path} Not Found",
                        Instance = httpcontext.Request.Path
                    };

                    await httpcontext.Response.WriteAsJsonAsync(problem);
                }
            }
            catch (Exception ex)
            {
                // logger error
                _logger.LogError(ex, "Something went wrong");
                //custom Error Response

                httpcontext.Response.StatusCode = StatusCodes.Status500InternalServerError;

                var problem = new ProblemDetails()
                {
                       Title= "An unexpected Error Occured",
                       Detail = ex.Message,
                       Instance = httpcontext.Request.Path,
                    Status = ex switch
                    {
                        NotFoundExecption => StatusCodes.Status404NotFound,
                        _=> StatusCodes.Status500InternalServerError,
                    },
           
                };
                httpcontext.Response.StatusCode = problem.Status.Value;
                await httpcontext.Response.WriteAsJsonAsync(problem);
               
            }
        }
    }
}
