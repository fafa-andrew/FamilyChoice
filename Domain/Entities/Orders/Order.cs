using Domain.Entities.Customers;
using Domain.Entities.Payments;
using Domain.Entities.Products;
using Domain.Exceptions;
using Domain.Shared;

namespace Domain.Entities.Orders;

public sealed class Order : OwnedBaseEntity
{
    private Order() { }

    private readonly List<OrderItem> _items = [];
    private readonly List<Payment> _payments = [];

    public string OrderNumber { get; private set; } = null!;
    public string Location { get; private set; } = null!;
    public string? Landmark { get; private set; }
    public string PhoneNumber { get; private set; } = null!;

    public long SubtotalPesewas { get; private set; }
    public long DeliveryFeePesewas { get; private set; }
    public long TotalPesewas { get; private set; }
    public string? Notes { get; private set; }
    public OrderStatus Status { get; private set; }

    public Customer Customer { get; private set; } = null!;
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public IReadOnlyCollection<Payment> Payments => _payments.AsReadOnly();

    public static readonly IReadOnlyList<OrderStatus> OpenStatuses =
    [
        OrderStatus.InProgress,
        OrderStatus.ReadyForDelivery,
        OrderStatus.Delivered,
        OrderStatus.RefundPending
    ];
    
    public static Order Create(
        string orderNumber,
        int customerId,
        string location,
        string? landmark,
        string phoneNumber,
        long deliveryFeePesewas,
        string? notes,
        IReadOnlyCollection<(ProductVariant Variant, int Quantity)> lines)
    {
        Guard.AgainstNull(lines, nameof(lines));
        if (lines.Count == 0) throw new DomainException("An order needs at least one item.");

        var order = new Order();

        order.SetStatus(OrderStatus.InProgress);
        order.SetOrderNumber(orderNumber);
        order.SetCustomerId(customerId);
        order.SetLocation(location);
        order.SetLandmark(landmark);
        order.SetPhoneNumber(phoneNumber);
        order.SetDeliveryFee(deliveryFeePesewas);
        order.SetNotes(notes);

        foreach (var (variant, quantity) in lines) order.AddItem(variant, quantity);

        return order;
    }

    public void SetOrderNumber(string orderNumber)
    {
        OrderNumber = Guard.AgainstBadString(
            orderNumber,
            50,
            nameof(orderNumber),
            Regexes.AlphaNumericRegex,
            "Order number is invalid.");
    }

    public void SetLocation(string location)
    {
        Location = Guard.AgainstBadString(
            location,
            500,
            nameof(location),
            Regexes.AlphaNumericRegex,
            "Location is invalid.");
    }

    public void SetLandmark(string? landmark)
    {
        Landmark = string.IsNullOrWhiteSpace(landmark)
            ? null
            : Guard.AgainstBadString(
                landmark,
                500,
                nameof(landmark),
                Regexes.AlphaNumericRegex,
                "Landmark is invalid.");
    }

    public void SetPhoneNumber(string phoneNumber)
    {
        PhoneNumber = Guard.AgainstBadPhone(
            phoneNumber,
            nameof(phoneNumber),
            "Phone number is invalid.");
    }

    private void SetDeliveryFee(long deliveryFeePesewas)
    {
        if (deliveryFeePesewas < 0) throw new ArgumentOutOfRangeException(nameof(deliveryFeePesewas));

        DeliveryFeePesewas = deliveryFeePesewas;
        RecalculateTotals();
    }

    public void SetNotes(string? notes)
    {
        Notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : Guard.AgainstBadString(
                notes,
                2000,
                nameof(notes),
                Regexes.AlphaNumericRegex,
                "Notes are invalid.");
    }

    internal void SetStatus(OrderStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status));
        Status = status;
    }

    private void AddItem(ProductVariant variant, int quantity)
    {
        Guard.AgainstNull(variant, nameof(variant));
        variant.EnsureCanBeOrdered();

        if (_items.Any(x => x.ProductVariantId == variant.Id))
            throw new InvalidOperationException("Product already exists in the order.");

        var item = OrderItem.Create(
            variant.Id,
            variant.Product.Name,
            variant.Unit,
            variant.PackSize,
            quantity,
            variant.PricePesewas);

        _items.Add(item);
        RecalculateTotals();
    }

    private void RecalculateTotals()
    {
        SubtotalPesewas = _items.Sum(x => x.TotalPesewas);
        TotalPesewas = checked(SubtotalPesewas + DeliveryFeePesewas);
    }
}