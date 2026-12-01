using Domain.Entities.Orders;
using Domain.Entities.Payments;
using Domain.Shared;

namespace Domain.Entities.Customers;

public sealed class Customer : BaseEntity
{
    private Customer() { }

    private readonly List<Order> _orders = [];
    private readonly List<Payment> _payments = [];

    public int UserId { get; private set; }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Location { get; private set; } = null!;
    public string? Landmark { get; private set; }

    public Cart? Cart { get; private set; }
    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();
    public IReadOnlyCollection<Payment> Payments => _payments.AsReadOnly();

    public static Customer Create(
        int userId,
        string firstName,
        string lastName,
        string location,
        string? landmark = null)
    {
        var customer = new Customer();

        customer.SetUserId(userId);
        customer.SetFirstName(firstName);
        customer.SetLastName(lastName);
        customer.SetLocation(location);
        customer.SetLandmark(landmark);

        return customer;
    }

    private void SetUserId(int userId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        UserId = userId;
    }

    public void SetFirstName(string firstName)
    {
        FirstName = Guard.AgainstBadString(
            firstName,
            100,
            nameof(firstName),
            Regexes.AlphaNumericRegex,
            "First name is invalid.");
    }

    public void SetLastName(string lastName)
    {
        LastName = Guard.AgainstBadString(
            lastName,
            100,
            nameof(lastName),
            Regexes.AlphaNumericRegex,
            "Last name is invalid.");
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
}