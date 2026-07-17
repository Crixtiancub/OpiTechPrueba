namespace EduApoyos.Application.DTOs;

public class SolicitudApoyoDto
{
    public Guid Id { get; set; }
    public Guid EstudianteId { get; set; }
    public string EstudianteNombre { get; set; } = string.Empty;
    public string EstudianteDocumento { get; set; } = string.Empty;
    public string TipoApoyo { get; set; } = string.Empty;
    public decimal MontoSolicitado { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaSolicitud { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public Guid? AsesorId { get; set; }
    public string? AsesorNombre { get; set; }
}
