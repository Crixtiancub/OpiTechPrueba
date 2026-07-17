using EduApoyos.Domain.Enums;

namespace EduApoyos.Domain.Entities;

public class HistorialEstado
{
    public Guid Id { get; set; }
    public Guid SolicitudId { get; set; }
    public EstadoSolicitud EstadoAnterior { get; set; }
    public EstadoSolicitud EstadoNuevo { get; set; }
    public DateTime FechaCambio { get; set; }
    public Guid UsuarioId { get; set; }
    public string Observacion { get; set; } = string.Empty;

    // Propiedades de navegación
    public SolicitudApoyo Solicitud { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
}
