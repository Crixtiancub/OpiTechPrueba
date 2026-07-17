namespace EduApoyos.Application.DTOs;

public class SolicitudDetailDto
{
    public SolicitudApoyoDto Solicitud { get; set; } = null!;
    public IEnumerable<HistorialEstadoDto> Historial { get; set; } = new List<HistorialEstadoDto>();
}
