using EventHub.Dominio;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infraestructura;

public class EventHubDbContext : DbContext
{
    public EventHubDbContext(DbContextOptions<EventHubDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Email).IsRequired().HasMaxLength(200);
            b.HasIndex(x => x.Email).IsUnique();
            b.Property(x => x.PasswordHash).IsRequired().HasMaxLength(300);
            b.Property(x => x.Rol).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Evento>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.NombreEvento).IsRequired().HasMaxLength(200);
            b.Property(x => x.Lugar).IsRequired().HasMaxLength(200);
            b.Property(x => x.Capacidad).IsRequired();

            b.HasOne(x => x.CreadoPorUsuario)
                .WithMany(u => u.EventosCreados)
                .HasForeignKey(x => x.CreadoPorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ticket>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Status).IsRequired();

            b.HasOne(x => x.Evento)
                .WithMany(e => e.Tickets)
                .HasForeignKey(x => x.IdEvento);

            b.HasOne(x => x.Usuario)
                .WithMany(u => u.Tickets)
                .HasForeignKey(x => x.IdUsuario);

            b.HasIndex(x => new { x.IdEvento, x.IdUsuario }).IsUnique();
        });
    }
}
