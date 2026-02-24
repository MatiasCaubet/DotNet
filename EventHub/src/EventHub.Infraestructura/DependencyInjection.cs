using EventHub.Aplicacion.Interfaces.Repositories;
using EventHub.Aplicacion.Interfaces.Services;
using EventHub.Aplicacion.Services;
using EventHub.Infraestructura.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventHub.Infraestructura;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<EventHubDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("EventHubDb")));

        services.AddScoped<IRepositorioEvento, RepositorioEvento>();
        services.AddScoped<IRepositorioTicket, RepositorioTicket>();
        services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
        services.AddScoped<IHasheadorPassword, HasheadorPassword>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<AuthService>();

        return services;
    }
}
