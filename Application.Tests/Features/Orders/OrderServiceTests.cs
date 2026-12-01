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
    public async Task GetForCustomerAsync_OwnOrder_ReturnsOrderWithItems()
    {
        var order = TestEntities.CreateOrder(id: 57, customerId: 7);

        var result = await CreateSut(RepositoryMocks.For(order)).GetForCustomerAsync(57, 7);

        result.OrderNumber.Should().Be("FC-20261130-7K3QX");
        result.Status.Should().Be(OrderStatus.InProgress);
        var item = result.Items.Should().ContainSingle().Subject;
        item.ProductName.Should().Be("Gari");
        item.PackSize.Should().Be(5);
        item.TotalPesewas.Should().Be(24000);
        result.TotalPesewas.Should().Be(25500);
    }

    [Fact]
    public async Task GetForCustomerAsync_SomeoneElsesOrder_ThrowsRecordNotFound()
    {
        var order = TestEntities.CreateOrder(id: 57, customerId: 7);

        var act = () => CreateSut(RepositoryMocks.For(order)).GetForCustomerAsync(57, 8);

        await act.Should().ThrowAsync<RecordNotFoundException>();
    }

    [Fact]
    public async Task ListForCustomerAsync_MixedCustomers_ReturnsOnlyTheirs()
    {
        var mine = TestEntities.CreateOrder(id: 57, customerId: 7);
        var theirs = TestEntities.CreateOrder(id: 58, customerId: 8);

        var result = await CreateSut(RepositoryMocks.For(mine, theirs)).ListForCustomerAsync(7);

        result.Should().ContainSingle().Which.Id.Should().Be(57);
    }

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
