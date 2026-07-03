using EMS.Persistence.Context;
using EMS.Persistence.Repositories.Implementations;
using Microsoft.Extensions.DependencyInjection;
using EMS.Application.Interfaces;


namespace EMS.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddSingleton<DapperContext>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();

        return services;
    }
}