using EventHub.Aplicacion.Interfaces.Services;
using EventHub.Dominio;
using EventHub.Infraestructura;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Api.Seed;

public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var section = config.GetSection("SeedAdmin");
        var email = section["Email"];
        var password = section["Password"];
        var nombreUsuario = section["NombreUsuario"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(nombreUsuario))
            return;

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EventHubDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IHasheadorPassword>();

        await db.Database.MigrateAsync();

        if (await db.Usuarios.AnyAsync(u => u.Email == email))
            return;

        var admin = new Usuario(nombreUsuario, email, string.Empty, "Admin");
        admin.PasswordHash = hasher.Hashear(admin, password);

        db.Usuarios.Add(admin);
        await db.SaveChangesAsync();
    }
}
