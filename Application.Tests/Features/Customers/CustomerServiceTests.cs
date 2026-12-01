using Application.Abstractions.Data.Repositories;
using Application.Abstractions.Identity;
using Application.Features.Customers;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Moq;

namespace Application.Tests.Features.Customers;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _customerRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CustomerService _sut;

    public CustomerServiceTests()
    {
        _sut = new CustomerService(
            _customerRepository.Object,
            new Mock<IBaseRepository<Order>>().Object,
            new Mock<IIdentityService>().Object,
            _unitOfWork.Object,
            TestMapper.Create());
    }

    private static CustomerDto NewCustomerDto(int userId = 3) => new()
    {
        UserId = userId,
        FirstName = "Ama",
        LastName = "Mensah",
        Location = "Osu, Accra",
        Landmark = "Opposite the Total filling station"
    };

    [Fact]
    public async Task CreateAsync_NewUser_AddsCustomerAndSaves()
    {
        Customer? added = null;
        _customerRepository.Setup(x => x.AddAsync(It.IsAny<Customer>())).Callback<Customer>(x => added = x);

        var result = await _sut.CreateAsync(NewCustomerDto());

        added.Should().NotBeNull();
        added!.UserId.Should().Be(3);
        result.FullName.Should().Be("Ama Mensah");
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_UserAlreadyHasProfile_ThrowsAndDoesNotSave()
    {
        var existing = TestEntities.CreateCustomer(userId: 3);
        _customerRepository.Setup(x => x.GetByUserIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var act = () => _sut.CreateAsync(NewCustomerDto(3));

        await act.Should().ThrowAsync<InvalidOperationException>();
        _customerRepository.Verify(x => x.AddAsync(It.IsAny<Customer>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ExistingCustomer_ChangesFieldsAndSaves()
    {
        var customer = TestEntities.CreateCustomer(id: 7);
        _customerRepository.WithData<ICustomerRepository, Customer>(customer);
        var dto = new CustomerDto
        {
            Id = 7,
            FirstName = "Akosua",
            LastName = "Boateng",
            Location = "Tema Community 25",
            Landmark = null
        };

        await _sut.UpdateAsync(dto);

        customer.FirstName.Should().Be("Akosua");
        customer.LastName.Should().Be("Boateng");
        customer.Location.Should().Be("Tema Community 25");
        customer.Landmark.Should().BeNull();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByUserIdAsync_NoProfile_ReturnsNull()
    {
        var result = await _sut.GetByUserIdAsync(99);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByUserIdAsync_ExistingProfile_ReturnsMappedDto()
    {
        var customer = TestEntities.CreateCustomer(id: 7, userId: 3);
        _customerRepository.Setup(x => x.GetByUserIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(customer);

        var result = await _sut.GetByUserIdAsync(3);

        result.Should().NotBeNull();
        result!.Id.Should().Be(7);
        result.Location.Should().Be("East Legon, Accra");
    }
}
