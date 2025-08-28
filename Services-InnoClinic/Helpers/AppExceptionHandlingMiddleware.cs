using Services.InnoClinic.Models.API;

namespace Services.InnoClinic.Helpers;

public class AppExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AppExceptionHandlingMiddleware> _logger;

    public AppExceptionHandlingMiddleware(RequestDelegate next,
                                            ILogger<AppExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Exception Occured: {ex.Message}");

            var resposne = new ApiResponse()
            {
                Success = false,
                ErrorCode = 500,
                Errors = new ErrorMessage("Internal Server Error")
            };

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(resposne);
        }

    }
}
