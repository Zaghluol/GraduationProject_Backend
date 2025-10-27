using Domain.Exceptions;
using Shared.ErrorModels;

namespace GraduationProjectBackend.MiddelWares
{
    public class GlobalErrorHandlingMiddelware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalErrorHandlingMiddelware> _logger;

        public GlobalErrorHandlingMiddelware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddelware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    await HandlingNotFoundEndPointAsync(context);
                }
            }
            catch (Exception ex)
            {
                //log Exception
                _logger.LogError(ex, ex.Message);
                await HandlingErrorAsync(context, ex);

            }
        }

        private static async Task HandlingErrorAsync(HttpContext context, Exception ex)
        {
            // 1. Set Status Code Foe Response
            // 2. Set Content Type Code Foe Response
            // 3. Response Objext (Body)
            // 4. Return Response

            //context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new ErrorDetailes()
            {
                ErrorMessage = ex.Message
            };
            response.StatusCode = ex switch
            {
                //NotFoundException => StatusCodes.Status404NotFound,
                //BadRequestException => StatusCodes.Status400BadRequest,
                UnAuthorizedException => StatusCodes.Status401Unauthorized,
                ValidationException => HandlingValidationExceptionAsync((ValidationException)ex, response),
                _ => StatusCodes.Status500InternalServerError,
            };

            context.Response.StatusCode = response.StatusCode;


            await context.Response.WriteAsJsonAsync(response);
        }

        private static async Task HandlingNotFoundEndPointAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            var response = new ErrorDetailes()
            {
                StatusCode = StatusCodes.Status404NotFound,
                ErrorMessage = $"End Point {context.Request.Path} is not found"
            };
            await context.Response.WriteAsJsonAsync(response);
        }
        private static int HandlingValidationExceptionAsync(ValidationException ex, ErrorDetailes response)
        {
            response.Errors = ex.Errors;
            return StatusCodes.Status400BadRequest; 
        }
    }
}
