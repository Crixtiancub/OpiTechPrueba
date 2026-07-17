using EduApoyos.Domain.Enums;

namespace EduApoyos.Domain.Entities;

public class Estudiante
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public TipoDocumento TipoDocumento { get; set; }
    public string ProgramaAcademico { get; set; } = string.Empty;
    public int Semestre { get; set; }

    // Propiedades de navegación
    public Usuario Usuario { get; set; } = null!;
    public ICollection<SolicitudApoyo> Solicitudes { get; set; } = new List<SolicitudApoyo>();
}
