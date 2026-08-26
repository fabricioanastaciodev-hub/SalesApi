using Sales.Application.Interfaces;
using Sales.Domain.Entities;
using System.Collections.Concurrent;

public class InMemorySaleRepository : ISaleRepository
{
    private static readonly ConcurrentDictionary<Guid, Sale> Database = new();

    public Task AddAsync(Sale sale)
    {
        Database.TryAdd(sale.Id, sale);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        Database.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Sale>> GetAllAsync()
    {
        return Task.FromResult(Database.Values.AsEnumerable());
    }

    public Task<Sale?> GetByIdAsync(Guid id)
    {
        Database.TryGetValue(id, out var sale);
        return Task.FromResult(sale);
    }

    public Task UpdateAsync(Sale sale)
    {
        Database[sale.Id] = sale;
        return Task.CompletedTask;
    }
}
