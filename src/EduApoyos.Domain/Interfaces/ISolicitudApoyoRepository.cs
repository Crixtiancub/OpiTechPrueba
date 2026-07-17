using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;

namespace EduApoyos.Domain.Interfaces;

public interface ISolicitudApoyoRepository : IRepository<SolicitudApoyo>
{
    Task<SolicitudApoyo?> GetDetailWithHistorialAsync(Guid id);
    Task<(IEnumerable<SolicitudApoyo> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        EstadoSolicitud? estado, 
        TipoApoyo? tipoApoyo);
    Task<IEnumerable<SolicitudApoyo>> GetByEstudianteIdAsync(Guid estudianteId);
}
