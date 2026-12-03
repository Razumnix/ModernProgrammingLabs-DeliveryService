using DeliveryService.Domain;
using Xunit;

namespace DeliveryService.Tests;

public class DeliveryOrderTests
{
    private static DeliveryOrder CreateOrder()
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
            "10",
            "25");

        return new DeliveryOrder(1, customer, address);
    }

    private static Courier CreateCourier()
    {
        return new Courier(
            1,
            "Andrii Kovalenko",
            "+380671234567");
    }

    [Fact]
    public void Constructor_SetsInitialStatus()
    {
        var order = CreateOrder();

        Assert.Equal(DeliveryStatus.Created, order.Status);
        Assert.Empty(order.Parcels);
        Assert.Equal(0m, order.TotalWeight);
        Assert.IsType<StandardDelivery>(order.DeliveryMethod);
    }

    [Fact]
    public void AddParcel_UpdatesTotalWeight()
    {
        var order = CreateOrder();

        order.AddParcel(new Parcel(1, "Documents", 2m));
        order.AddParcel(new Parcel(2, "Equipment", 6m));

        Assert.Equal(2, order.Parcels.Count);
        Assert.Equal(8m, order.TotalWeight);
    }

    [Fact]
    public void AddParcel_DuplicateId_ThrowsException()
    {
        var order = CreateOrder();

        order.AddParcel(new Parcel(1, "Documents", 2m));

        Assert.Throws<DomainRuleViolationException>(
            () => order.AddParcel(
                new Parcel(1, "Package", 5m)));

        Assert.Single(order.Parcels);
        Assert.Equal(2m, order.TotalWeight);
    }

    [Fact]
    public void AssignCourier_ChangesStatus()
    {
        var order = CreateOrder();
        var courier = CreateCourier();

        order.AssignCourier(courier);

        Assert.Same(courier, order.Courier);
        Assert.Equal(
            DeliveryStatus.CourierAssigned,
            order.Status);
    }

    [Fact]
    public void StartDelivery_WithoutCourier_ThrowsException()
    {
        var order = CreateOrder();

        order.AddParcel(new Parcel(1, "Package", 5m));

        Assert.Throws<DomainRuleViolationException>(
            () => order.StartDelivery());

        Assert.Equal(DeliveryStatus.Created, order.Status);
    }

    [Fact]
    public void StartDelivery_EmptyOrder_ThrowsException()
    {
        var order = CreateOrder();

        order.AssignCourier(CreateCourier());

        Assert.Throws<DomainRuleViolationException>(
            () => order.StartDelivery());

        Assert.Equal(
            DeliveryStatus.CourierAssigned,
            order.Status);
    }

    [Fact]
    public void StartDelivery_ValidOrder_ChangesStatus()
    {
        var order = CreateOrder();

        order.AddParcel(new Parcel(1, "Package", 5m));
        order.AssignCourier(CreateCourier());
        order.StartDelivery();

        Assert.Equal(
            DeliveryStatus.InTransit,
            order.Status);
    }

    [Fact]
    public void CompleteDelivery_RaisesEventOnce()
    {
        var order = CreateOrder();

        int eventCount = 0;

        order.DeliveryCompleted += (_, _) => eventCount++;

        order.AddParcel(new Parcel(1, "Package", 5m));
        order.AssignCourier(CreateCourier());
        order.StartDelivery();
        order.CompleteDelivery();

        Assert.Equal(
            DeliveryStatus.Delivered,
            order.Status);

        Assert.Equal(1, eventCount);

        Assert.Throws<DomainRuleViolationException>(
            () => order.CompleteDelivery());

        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void CompleteDelivery_InvalidStatus_DoesNotRaiseEvent()
    {
        var order = CreateOrder();

        int eventCount = 0;

        order.DeliveryCompleted += (_, _) => eventCount++;

        Assert.Throws<DomainRuleViolationException>(
            () => order.CompleteDelivery());

        Assert.Equal(0, eventCount);
        Assert.Equal(DeliveryStatus.Created, order.Status);
    }

    [Fact]
    public void Cancel_CreatedOrder_ChangesStatus()
    {
        var order = CreateOrder();

        order.Cancel();

        Assert.Equal(
            DeliveryStatus.Cancelled,
            order.Status);
    }

    [Fact]
    public void Cancel_DeliveredOrder_ThrowsException()
    {
        var order = CreateOrder();

        order.AddParcel(new Parcel(1, "Package", 5m));
        order.AssignCourier(CreateCourier());
        order.StartDelivery();
        order.CompleteDelivery();

        Assert.Throws<DomainRuleViolationException>(
            () => order.Cancel());

        Assert.Equal(
            DeliveryStatus.Delivered,
            order.Status);
    }

    [Fact]
    public void AddParcel_AfterCourierAssignment_ThrowsException()
    {
        var order = CreateOrder();

        order.AssignCourier(CreateCourier());

        Assert.Throws<DomainRuleViolationException>(
            () => order.AddParcel(
                new Parcel(1, "Package", 5m)));

        Assert.Empty(order.Parcels);
    }
}