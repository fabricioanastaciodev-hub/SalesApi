using Sales.Application.Responses;
using Sales.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Interfaces
{
    public interface ISaleRepository
    {
        Task AddAsync(Sale sale);

        Task<Sale?> GetByIdAsync(Guid id);

        Task<IEnumerable<Sale>> GetAllAsync();

        Task UpdateAsync(Sale sale);

        Task DeleteAsync(Guid id);
    }
}
