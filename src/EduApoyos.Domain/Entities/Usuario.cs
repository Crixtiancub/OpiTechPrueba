using EduApoyos.Domain.Enums;

namespace EduApoyos.Domain.Entities;

public class Usuario
{
    public Guid Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
    public DateTime FechaRegistro { get; set; }

    // Propiedades de navegación
    public Estudiante? Estudiante { get; set; }
    public ICollection<SolicitudApoyo> SolicitudesGestionadas { get; set; } = new List<SolicitudApoyo>();
    public ICollection<HistorialEstado> Historiales { get; set; } = new List<HistorialEstado>();
}
