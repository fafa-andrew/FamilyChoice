using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Application.Features.Orders;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Orders;
using Domain.Exceptions;
using Moq;

namespace Application.Tests.Features.Orders;

public class OrderServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private OrderService CreateSut(Mock<IBaseRepository<Order>> repository) =>
        new(repository.Object, _unitOfWork.Object, TestMapper.Create());

    [Fact]
    public async Task ChangeStatusAsync_AllowedTrigger_MovesOrderAndSaves()
    {
        var order = TestEntities.CreateOrder(id: 57);

        await CreateSut(RepositoryMocks.For(order)).ChangeStatusAsync(57, OrderStatusTrigger.MarkReady);

        order.Status.Should().Be(OrderStatus.ReadyForDelivery);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangeStatusAsync_DisallowedTrigger_ThrowsAndDoesNotSave()
    {
        var order = TestEntities.CreateOrder(id: 57);

        var act = () => CreateSut(RepositoryMocks.For(order)).ChangeStatusAsync(57, OrderStatusTrigger.Complete);

        await act.Should().ThrowAsync<StateTransitionException>();
        order.Status.Should().Be(OrderStatus.InProgress);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChangeStatusAsync_Refund_ThrowsWithoutLoadingOrder()
    {
        var repository = RepositoryMocks.For(TestEntities.CreateOrder(id: 57));

        var act = () => CreateSut(repository).ChangeStatusAsync(57, OrderStatusTrigger.Refund);

        await act.Should().ThrowAsync<InvalidOperationException>();
        repository.Verify(x => x.GetAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<Func<IQueryable<Order>, IQueryable<Order>>?>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
