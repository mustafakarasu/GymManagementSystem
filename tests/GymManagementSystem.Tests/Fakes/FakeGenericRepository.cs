using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Common;

namespace GymManagementSystem.Tests.Fakes;

public class FakeGenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly List<T> Items = new();

    public IReadOnlyList<T> StoredItems => Items;

    public Task<T?> GetByIdAsync(int id)
    {
        return Task.FromResult(Items.FirstOrDefault(entity => entity.Id == id && !entity.IsDeleted));
    }

    public Task<List<T>> GetAllAsync()
    {
        return Task.FromResult(Items.Where(entity => !entity.IsDeleted).ToList());
    }

    public Task AddAsync(T entity)
    {
        if (entity.Id == 0)
        {
            entity.Id = Items.Count == 0 ? 1 : Items.Max(item => item.Id) + 1;
        }

        Items.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(T entity)
    {
        var index = Items.FindIndex(item => item.Id == entity.Id);
        if (index >= 0)
        {
            Items[index] = entity;
        }
    }

    public void Delete(T entity)
    {
        entity.IsDeleted = true;
        Update(entity);
    }

    public Task<bool> ExistsAsync(int id)
    {
        return Task.FromResult(Items.Any(entity => entity.Id == id && !entity.IsDeleted));
    }
}
