using Domain.Entities.Customers;

namespace Application.Abstractions.Data.Repositories;

public interface ICustomerRepository : IBaseRepository<Customer>
{
    Task<Customer?> GetByUserIdAsync(int userId, CancellationToken ct = default);
}
