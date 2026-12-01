using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Application.Abstractions.Identity;
using Application.Features.Orders;
using Application.Shared;
using Domain.DI;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Customers;

public interface ICustomerService : IFeatureService<CustomerDto>, IGetAndDeleteService<Customer, CustomerDto>
{
    Task<CustomerDto?> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<CustomerDetails> GetDetailsAsync(int id, CancellationToken ct = default);
}

[AutoRegister]
public sealed class CustomerService(
    ICustomerRepository customerRepository,
    IBaseRepository<Order> orderRepository,
    IIdentityService identityService,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : GetAndDeleteService<Customer, CustomerDto>(customerRepository, unitOfWork, mapper), ICustomerService
{
    private readonly ICustomerRepository _customerRepository = customerRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<CustomerDto> CreateAsync(CustomerDto dto, CancellationToken ct = default)
    {
        var existingCustomer = await _customerRepository.GetByUserIdAsync(dto.UserId, ct);
        if (existingCustomer is not null)
            throw new InvalidOperationException("This user already has a customer profile.");

        var customer = Customer.Create(dto.UserId, dto.FirstName, dto.LastName, dto.Location, dto.Landmark);

        await _customerRepository.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync(ct);

        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task UpdateAsync(CustomerDto dto, CancellationToken ct = default)
    {
        var customer = await _customerRepository.GetAsync(dto.Id, true, ct: ct);

        customer.SetFirstName(dto.FirstName);
        customer.SetLastName(dto.LastName);
        customer.SetLocation(dto.Location);
        customer.SetLandmark(dto.Landmark);

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<CustomerDto?> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var customer = await _customerRepository.GetByUserIdAsync(userId, ct);
        return customer is null ? null : _mapper.Map<CustomerDto>(customer);
    }

    public async Task<CustomerDetails> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var customer = await _customerRepository.GetAsync(id, ct: ct);
        var user = await identityService.FindByIdAsync(customer.UserId);

        var orders = await orderRepository
            .All(q => q.WhereCustomer(id).OrderByNewest())
            .ToListAsync(ct);

        var keptOrders = orders.AsQueryable().WhereNotRefunded();
        var spentPesewas = keptOrders.Sum(x => x.TotalPesewas);

        var customerDto = _mapper.Map<CustomerDto>(customer);
        var orderDtos = _mapper.Map<List<OrderDto>>(orders);

        return new CustomerDetails(customerDto, user?.Email, user?.PhoneNumber, orderDtos, spentPesewas);
    }
}
