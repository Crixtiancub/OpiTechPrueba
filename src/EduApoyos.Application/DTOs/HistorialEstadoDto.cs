namespace EduApoyos.Application.DTOs;

public class HistorialEstadoDto
{
    public Guid Id { get; set; }
    public Guid SolicitudId { get; set; }
    public string EstadoAnterior { get; set; } = string.Empty;
    public string EstadoNuevo { get; set; } = string.Empty;
    public DateTime FechaCambio { get; set; }
    public Guid UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public string Observacion { get; set; } = string.Empty;
}
