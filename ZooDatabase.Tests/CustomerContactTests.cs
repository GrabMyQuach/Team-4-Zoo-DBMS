using System.Security.Claims;
using ZooDatabase.Data;
using Xunit;

namespace ZooDatabase.Tests;

// Customer emails and phone numbers are only for front-desk and office roles (audit ZOO-03).
public class CustomerContactTests
{
    private static ClaimsPrincipal As(string role) =>
        new(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, role) }, "test"));

    [Theory]
    [InlineData("DBA")]
    [InlineData("SuperUser")]
    [InlineData("Admin")]
    [InlineData("Cashier")]
    public void Sales_and_office_roles_see_contact_details(string role) =>
        Assert.True(SalesOptions.CanSeeContact(As(role)));

    [Theory]
    [InlineData("ReadOnly")]
    [InlineData("Zookeeper")]
    [InlineData("Veterinarian")]
    [InlineData("TourGuide")]
    [InlineData("Customer")]
    public void Other_roles_do_not(string role) =>
        Assert.False(SalesOptions.CanSeeContact(As(role)));

    [Fact]
    public void Signed_out_visitors_do_not() =>
        Assert.False(SalesOptions.CanSeeContact(new ClaimsPrincipal(new ClaimsIdentity())));
}
