using EduApoyos.Domain.Enums;

namespace EduApoyos.Domain.Entities;

public class SolicitudApoyo
{
    public Guid Id { get; set; }
    public Guid EstudianteId { get; set; }
    public TipoApoyo TipoApoyo { get; set; }
    public decimal MontoSolicitado { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public EstadoSolicitud Estado { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public Guid? AsesorId { get; set; }

    // Propiedades de navegación
    public Estudiante Estudiante { get; set; } = null!;
    public Usuario? Asesor { get; set; }
    public ICollection<HistorialEstado> HistorialEstados { get; set; } = new List<HistorialEstado>();
}
