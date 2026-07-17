using EduApoyos.Domain.Entities;

namespace EduApoyos.Domain.Interfaces;

public interface IEstudianteRepository : IRepository<Estudiante>
{
    Task<Estudiante?> GetByUsuarioIdAsync(Guid usuarioId);
    Task<Estudiante?> GetWithUsuarioByIdAsync(Guid id);
    Task<(IEnumerable<Estudiante> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
}
