using Application.Abstractions.Data.Repositories;
using Domain.DI;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

[AutoRegister]
public sealed class UnitOfWork(ApplicationDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, CancellationToken ct)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);
            await action(ct);           
            await db.SaveChangesAsync(ct); 
            await tx.CommitAsync(ct);
        });
    }
}