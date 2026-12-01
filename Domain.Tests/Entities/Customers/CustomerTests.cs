using Domain.Entities.Customers;

namespace Domain.Tests.Entities.Customers;

public class CustomerTests
{
    [Fact]
    public void Create_ValidValues_SetsProperties()
    {
        var customer = Customer.Create(3, " Ama ", "Mensah", "Osu, Accra", "Opposite the Total filling station");

        Assert.Equal(3, customer.UserId);
        Assert.Equal("Ama", customer.FirstName);
        Assert.Equal("Mensah", customer.LastName);
        Assert.Equal("Osu, Accra", customer.Location);
        Assert.Equal("Opposite the Total filling station", customer.Landmark);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_UserIdNotPositive_Throws(int userId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Customer.Create(userId, "Ama", "Mensah", "Osu"));
    }

    [Fact]
    public void Create_BlankLandmark_StoresNull()
    {
        var customer = Customer.Create(3, "Ama", "Mensah", "Osu", "   ");

        Assert.Null(customer.Landmark);
    }

    [Fact]
    public void SetFirstName_Over100Characters_Throws()
    {
        var customer = Customer.Create(3, "Ama", "Mensah", "Osu");
        var longName = new string('a', 101);

        Assert.Throws<ArgumentException>(() => customer.SetFirstName(longName));
    }
}
