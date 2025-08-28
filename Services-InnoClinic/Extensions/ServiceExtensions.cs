using Services.InnoClinic.BLL;
using Services.InnoClinic.BLL.Services;
using Services.InnoClinic.Models.Database;

namespace Services.InnoClinic.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddServicesService(this IServiceCollection services)
    {
        services.AddScoped<IGenericService<Service>, ServicesService>();
        services.AddScoped<IGenericService<Specialization>, SpecializationService>();

        return services;
    }
}
