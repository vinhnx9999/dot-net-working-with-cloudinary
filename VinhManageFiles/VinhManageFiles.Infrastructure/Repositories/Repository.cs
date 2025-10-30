using Microsoft.EntityFrameworkCore;
using VinhManageFiles.Domain.Interfaces;
using VinhManageFiles.Infrastructure.Persistence;

namespace VinhManageFiles.Infrastructure.Repositories;

public class Repository<T>(VinhManageAppDbContext context) : IRepository<T> where T : class
{
    protected readonly VinhManageAppDbContext _context = context;

    public async Task<T?> GetByIdAsync(Guid id)
        => await _context.Set<T>().FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        _context.Set<T>().Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _context.Set<T>().Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        return false;
    }

    protected async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();

}
