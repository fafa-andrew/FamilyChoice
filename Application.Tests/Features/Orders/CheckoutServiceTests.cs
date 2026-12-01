using Application.Abstractions.Data.Repositories;
using Application.Abstractions.Identity;
using Application.Abstractions.Utils;
using Application.Features.Orders;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Domain.Entities.Payments;
using Domain.Exceptions;
using Moq;

namespace Application.Tests.Features.Orders;

public class CheckoutServiceTests
{
    private const long DeliveryFee = 1500;
    private const long CartTotal = 24000 + DeliveryFee;

    private readonly Mock<ICustomerRepository> _customerRepository = new();
    private readonly Mock<IBaseRepository<Order>> _orderRepository = new();
    private readonly Mock<IBaseRepository<Payment>> _paymentRepository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICodeGenerator> _codeGenerator = new();
    private Mock<IBaseRepository<Cart>> _cartRepository = RepositoryMocks.For<Cart>();

    private Order? _addedOrder;
    private Payment? _addedPayment;

    public CheckoutServiceTests()
    {
        var customer = TestEntities.CreateCustomer(id: 7, userId: 3);
        _customerRepository.WithData<ICustomerRepository, Customer>(customer);

        _identityService
            .Setup(x => x.FindByIdAsync(3))
            .ReturnsAsync(User("024 412 3456"));

        _codeGenerator.Setup(x => x.Generate(true, 5)).Returns("7K3QX");

        _orderRepository.Setup(x => x.AddAsync(It.IsAny<Order>())).Callback<Order>(x => _addedOrder = x);
        _paymentRepository.Setup(x => x.AddAsync(It.IsAny<Payment>())).Callback<Payment>(x => _addedPayment = x);

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Callback(() => _addedOrder?.WithId(57))
            .ReturnsAsync(1);

        _unitOfWork
            .Setup(x => x.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task>>(), It.IsAny<CancellationToken>()))
            .Returns((Func<CancellationToken, Task> action, CancellationToken ct) => action(ct));
    }

    private static UserDto User(string? phoneNumber) =>
        new(3, "ama@example.com", phoneNumber, true, false, null, null, null, DateTime.UtcNow);

    private static CheckoutRequest Request(long amountPaid = CartTotal) =>
        new(7, DeliveryFee, PaymentMethod.MobileMoney, MomoNetwork.MTN, "0244123456", "MOMO-REF-123", amountPaid);

    private Cart GivenCart(string? notes = null)
    {
        var cart = TestEntities.CreateCart(lines: (TestEntities.CreateVariant(id: 1, pricePesewas: 12000), 2));
        cart.SetNotes(notes);
        _cartRepository = RepositoryMocks.For(cart);

        return cart;
    }

    private CheckoutService CreateSut() => new(
        _customerRepository.Object,
        _cartRepository.Object,
        _orderRepository.Object,
        _paymentRepository.Object,
        _identityService.Object,
        _unitOfWork.Object,
        _codeGenerator.Object,
        TestMapper.Create());

    [Fact]
    public async Task CompleteAsync_PaidCart_CreatesInProgressOrderFromCustomerProfile()
    {
        GivenCart("Call when you arrive");

        var result = await CreateSut().CompleteAsync(Request());

        result.Status.Should().Be(OrderStatus.InProgress);
        result.OrderNumber.Should().MatchRegex(@"^FC-\d{8}-7K3QX$");
        result.Location.Should().Be("East Legon, Accra");
        result.Landmark.Should().Be("Near the Shell station");
        result.PhoneNumber.Should().Be("233244123456");
        result.Notes.Should().Be("Call when you arrive");
        result.TotalPesewas.Should().Be(CartTotal);
        result.Items.Should().ContainSingle().Which.Quantity.Should().Be(2);
    }

    [Fact]
    public async Task CompleteAsync_PaidCart_RecordsSucceededPaymentForOrder()
    {
        GivenCart();

        await CreateSut().CompleteAsync(Request());

        _addedPayment.Should().NotBeNull();
        _addedPayment!.Status.Should().Be(PaymentStatus.Succeeded);
        _addedPayment.OrderId.Should().Be(57);
        _addedPayment.CustomerId.Should().Be(7);
        _addedPayment.AmountPesewas.Should().Be(CartTotal);
        _addedPayment.ProviderReference.Should().Be("MOMO-REF-123");
    }

    [Fact]
    public async Task CompleteAsync_PaidCart_ClearsCartInsideTransaction()
    {
        var cart = GivenCart("Call when you arrive");

        await CreateSut().CompleteAsync(Request());

        cart.Items.Should().BeEmpty();
        cart.Notes.Should().BeNull();
        _unitOfWork.Verify(x => x.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CompleteAsync_AmountPaidDiffersFromTotal_ThrowsBeforeSaving()
    {
        var cart = GivenCart();

        var act = () => CreateSut().CompleteAsync(Request(amountPaid: CartTotal - 100));

        await act.Should().ThrowAsync<DomainException>();
        cart.Items.Should().ContainSingle();
        _unitOfWork.Verify(x => x.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task>>(), It.IsAny<CancellationToken>()), Times.Never);
        _orderRepository.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task CompleteAsync_EmptyCart_ThrowsInvalidOperationException()
    {
        var act = () => CreateSut().CompleteAsync(Request());

        await act.Should().ThrowAsync<InvalidOperationException>();
        _orderRepository.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Never);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task CompleteAsync_AccountWithoutPhone_ThrowsDomainException(string? phoneNumber)
    {
        GivenCart();
        _identityService.Setup(x => x.FindByIdAsync(3)).ReturnsAsync(User(phoneNumber));

        var act = () => CreateSut().CompleteAsync(Request());

        await act.Should().ThrowAsync<DomainException>();
        _orderRepository.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Never);
    }
}
