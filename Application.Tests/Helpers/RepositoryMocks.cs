using Application.Abstractions.Data.Repositories;
using Domain.Shared;
using Moq;

namespace Application.Tests.Helpers;

public static class RepositoryMocks
{
    public static Mock<TRepository> WithData<TRepository, T>(this Mock<TRepository> repository, params T[] entities)
        where TRepository : class, IBaseRepository<T>
        where T : BaseEntity
    {
        var data = new TestAsyncEnumerable<T>(entities);

        repository
            .Setup(x => x.All(It.IsAny<Func<IQueryable<T>, IQueryable<T>>?>(), It.IsAny<bool>()))
            .Returns((Func<IQueryable<T>, IQueryable<T>>? query, bool _) => query is null ? data : query(data));

        foreach (var entity in entities)
        {
            repository
                .Setup(x => x.GetAsync(entity.Id, It.IsAny<bool>(), It.IsAny<Func<IQueryable<T>, IQueryable<T>>?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(entity);
        }

        return repository;
    }

    public static Mock<IBaseRepository<T>> For<T>(params T[] entities) where T : BaseEntity
    {
        var repository = new Mock<IBaseRepository<T>>();
        return repository.WithData<IBaseRepository<T>, T>(entities);
    }
}
