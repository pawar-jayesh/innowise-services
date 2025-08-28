using Services.InnoClinic.DAL;
using Services.InnoClinic.DAL.Repositories;
using Services.InnoClinic.Models.Database;

namespace Services.InnoClinic.Extensions;

public static class RepositoryExtension
{
    public static IServiceCollection AddServiceRepositories(this IServiceCollection services)
    {
        services.AddScoped<IGenericRepository<Service>, ServicesRepository>();
        services.AddScoped<IGenericRepository<Specialization>, SpecializationRepository>();

        return services;
    }

}
