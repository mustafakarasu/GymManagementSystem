using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Persistence.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly GymDbContext Context;
    protected readonly DbSet<T> DbSet;

    public GenericRepository(GymDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await DbSet.FirstOrDefaultAsync(entity => entity.Id == id && !entity.IsDeleted);
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await DbSet
            .Where(entity => !entity.IsDeleted)
            .ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await DbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        DbSet.Update(entity);
    }

    public void Delete(T entity)
    {
        entity.IsDeleted = true;
        DbSet.Update(entity);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await DbSet.AnyAsync(entity => entity.Id == id && !entity.IsDeleted);
    }
}
