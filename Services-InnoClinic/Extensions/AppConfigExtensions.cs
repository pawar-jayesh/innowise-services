namespace Services.InnoClinic.Extensions;

public static class AppConfigExtensions
{
    public static IServiceCollection AddServiceController(this IServiceCollection services)
    {
        services.AddControllers();
        return services;
    }

    public static WebApplication UseServiceController(this WebApplication app)
    {
        app.MapControllers();
        return app;
    }

    public static WebApplication UseServiceCors(this WebApplication app)
    {
        app.UseCors();
        return app;
    }

    public static WebApplication UseServiceHttpsRedirect(this WebApplication app)
    {
        app.UseHttpsRedirection();
        return app;
    }

}
