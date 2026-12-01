using Application.Abstractions.Data.Repositories;
using Domain.DI;
using Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

[AutoRegister]
public class CustomerRepository(
    ApplicationDbContext db)
    : BaseRepository<Customer>(db), ICustomerRepository
{
    public async Task<Customer?> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var customers = All();
        return await customers.SingleOrDefaultAsync(x => x.UserId == userId, ct);
    }
}
