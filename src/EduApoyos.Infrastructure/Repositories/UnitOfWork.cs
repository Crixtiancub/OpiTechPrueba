using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Interfaces;
using EduApoyos.Infrastructure.Persistence;

namespace EduApoyos.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private ISolicitudApoyoRepository? _solicitudes;
    private IEstudianteRepository? _estudiantes;
    private IUsuarioRepository? _usuarios;
    private IRepository<HistorialEstado>? _historialEstados;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public ISolicitudApoyoRepository Solicitudes => 
        _solicitudes ??= new SolicitudApoyoRepository(_context);

    public IEstudianteRepository Estudiantes => 
        _estudiantes ??= new EstudianteRepository(_context);

    public IUsuarioRepository Usuarios => 
        _usuarios ??= new UsuarioRepository(_context);

    public IRepository<HistorialEstado> HistorialEstados => 
        _historialEstados ??= new Repository<HistorialEstado>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
