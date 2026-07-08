using RepositoryDemo.Domain.Abstractions;

namespace RepositoryDemo.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly List<T> _items = new();

    public Task<T?> GetByIdAsync(int id)
    {
        if (id >= 0 && id < _items.Count)
        {
            return Task.FromResult<T?>(_items[id]);
        }

        return Task.FromResult<T?>(null);
    }

    public Task<IReadOnlyList<T>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyList<T>>(_items.ToList());
    }

    public Task AddAsync(T entity)
    {
        _items.Add(entity);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(T entity)
    {
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        if (id >= 0 && id < _items.Count)
        {
            _items.RemoveAt(id);
        }

        return Task.CompletedTask;
    }
}
