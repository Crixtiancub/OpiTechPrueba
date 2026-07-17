using EduApoyos.Domain.Entities;

namespace EduApoyos.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ISolicitudApoyoRepository Solicitudes { get; }
    IEstudianteRepository Estudiantes { get; }
    IUsuarioRepository Usuarios { get; }
    IRepository<HistorialEstado> HistorialEstados { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
