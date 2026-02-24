namespace EventHub.Dominio;

public class Usuario
{
    public Guid Id { get; private set; } 
    public string NombreUsuario { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; private set; } = "User";
    public DateTime FechaCreacion { get; private set; } = DateTime.UtcNow;
    public ICollection<Evento> EventosCreados { get; private set; } = new List<Evento>();
    public ICollection<Ticket> Tickets { get; private set; } = new List<Ticket>();

    private Usuario() { }

    public Usuario(string nombreUsuario, string email, string passwordHash, string rol)
    {
        this.Id= Guid.NewGuid();
        
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new ArgumentException("NombreUsuario requerido");
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email requerido");

        this.NombreUsuario = nombreUsuario.Trim();
        this.Email = email.Trim();
        this.PasswordHash = passwordHash;
        this.Rol = string.IsNullOrWhiteSpace(rol) ? "User" : rol.Trim();
    }
}
