using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using EduApoyos.Domain.Interfaces;
using EduApoyos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduApoyos.Infrastructure.Repositories;

public class SolicitudApoyoRepository : Repository<SolicitudApoyo>, ISolicitudApoyoRepository
{
    public SolicitudApoyoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<SolicitudApoyo?> GetDetailWithHistorialAsync(Guid id)
    {
        return await _dbSet
            .Include(s => s.Estudiante)
                .ThenInclude(e => e.Usuario)
            .Include(s => s.Asesor)
            .Include(s => s.HistorialEstados)
                .ThenInclude(h => h.Usuario)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<(IEnumerable<SolicitudApoyo> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        EstadoSolicitud? estado, 
        TipoApoyo? tipoApoyo)
    {
        var query = _dbSet
            .Include(s => s.Estudiante)
                .ThenInclude(e => e.Usuario)
            .Include(s => s.Asesor)
            .AsNoTracking();

        if (estado.HasValue)
        {
            query = query.Where(s => s.Estado == estado.Value);
        }

        if (tipoApoyo.HasValue)
        {
            query = query.Where(s => s.TipoApoyo == tipoApoyo.Value);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(s => s.FechaSolicitud)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<SolicitudApoyo>> GetByEstudianteIdAsync(Guid estudianteId)
    {
        return await _dbSet
            .Include(s => s.Estudiante)
                .ThenInclude(e => e.Usuario)
            .Include(s => s.Asesor)
            .Where(s => s.EstudianteId == estudianteId)
            .OrderByDescending(s => s.FechaSolicitud)
            .ToListAsync();
    }
}
