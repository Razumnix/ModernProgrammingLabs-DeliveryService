using DeliveryService.Domain;
using Xunit;

namespace DeliveryService.Tests;

public class DeliveryMethodTests
{
    [Theory]
    [InlineData(1, 60)]
    [InlineData(5, 100)]
    [InlineData(10, 150)]
    [InlineData(25, 300)]
    public void StandardDelivery_CalculatesCorrectCost(
        int weight, int expected)
    {
        var method = new StandardDelivery();

        Assert.Equal(
            (decimal)expected,
            method.CalculateCost(weight));
    }

    [Theory]
    [InlineData(1, 120)]
    [InlineData(5, 200)]
    [InlineData(10, 300)]
    [InlineData(25, 600)]
    public void ExpressDelivery_CalculatesCorrectCost(
        int weight, int expected)
    {
        var method = new ExpressDelivery();

        Assert.Equal(
            (decimal)expected,
            method.CalculateCost(weight));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void StandardDelivery_InvalidWeight_ThrowsException(
        int weight)
    {
        var method = new StandardDelivery();

        Assert.Throws<ArgumentException>(
            () => method.CalculateCost(weight));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void ExpressDelivery_InvalidWeight_ThrowsException(
        int weight)
    {
        var method = new ExpressDelivery();

        Assert.Throws<ArgumentException>(
            () => method.CalculateCost(weight));
    }

    [Fact]
    public void CalculateDeliveryCost_EmptyOrder_ThrowsException()
    {
        var customer = new Customer
        {
            Id = 1,
            Name = "Ivan Petrenko",
            Phone = "+380501234567"
        };

        var address = new DeliveryAddress(
            "Poltava",
            "Sobornosti Street",
            "10");

        var order = new DeliveryOrder(
            1, customer, address);

        Assert.Throws<DomainRuleViolationException>(
            () => order.CalculateDeliveryCost(
                new StandardDelivery()));
    }

    [Fact]
    public void CalculateDeliveryCost_ValidOrder_ReturnsCorrectCost()
    {
        var customer = new Customer
        {
            Id = 1,
            Name = "Ivan Petrenko",
            Phone = "+380501234567"
        };

        var address = new DeliveryAddress(
            "Poltava",
            "Sobornosti Street",
            "10");

        var order = new DeliveryOrder(
            1, customer, address);

        order.AddParcel(new Parcel(1, "Documents", 2m));
        order.AddParcel(new Parcel(2, "Equipment", 3m));

        Assert.Equal(
            100m,
            order.CalculateDeliveryCost(
                new StandardDelivery()));

        Assert.Equal(
            200m,
            order.CalculateDeliveryCost(
                new ExpressDelivery()));
    }
}