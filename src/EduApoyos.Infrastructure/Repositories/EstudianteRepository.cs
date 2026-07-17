using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Interfaces;
using EduApoyos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduApoyos.Infrastructure.Repositories;

public class EstudianteRepository : Repository<Estudiante>, IEstudianteRepository
{
    public EstudianteRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Estudiante?> GetByUsuarioIdAsync(Guid usuarioId)
    {
        return await _dbSet
            .Include(e => e.Usuario)
            .FirstOrDefaultAsync(e => e.UsuarioId == usuarioId);
    }

    public async Task<Estudiante?> GetWithUsuarioByIdAsync(Guid id)
    {
        return await _dbSet
            .Include(e => e.Usuario)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<(IEnumerable<Estudiante> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
    {
        var query = _dbSet.Include(e => e.Usuario).AsNoTracking();

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(e => e.Usuario.NombreCompleto)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
