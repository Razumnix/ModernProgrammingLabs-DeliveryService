namespace DeliveryService.Domain;

public class DeliveryOrder
{
    private readonly List<Parcel> _parcels = [];

    public int Id { get; }
    public Customer Customer { get; }
    public DeliveryAddress DeliveryAddress { get; }
    public Courier? Courier { get; private set; }

    public DeliveryStatus Status { get; private set; }

    public IDeliveryMethod DeliveryMethod { get; private set; }

    public event EventHandler<DeliveryOrder>? DeliveryCompleted;

    public IReadOnlyCollection<Parcel> Parcels =>
        _parcels.AsReadOnly();

    public decimal TotalWeight =>
        _parcels.Sum(parcel => parcel.Weight);

    public DeliveryOrder(
        int id,
        Customer customer,
        DeliveryAddress deliveryAddress)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(deliveryAddress);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            customer.Name);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            customer.Phone);

        Id = id;
        Customer = customer;
        DeliveryAddress = deliveryAddress;

        Status = DeliveryStatus.Created;
        DeliveryMethod = new StandardDelivery();
    }

    public void AddParcel(Parcel parcel)
    {
        ArgumentNullException.ThrowIfNull(parcel);

        if (Status != DeliveryStatus.Created)
            throw new InvalidOperationException(
                "Parcels can only be added to a created order.");

        if (_parcels.Any(p => p.Id == parcel.Id))
            throw new InvalidOperationException(
                "Parcel already exists in this order.");

        _parcels.Add(parcel);
    }

    public void SetDeliveryMethod(IDeliveryMethod method)
    {
        ArgumentNullException.ThrowIfNull(method);

        if (Status != DeliveryStatus.Created)
            throw new InvalidOperationException(
                "Delivery method cannot be changed.");

        DeliveryMethod = method;
    }

    public void AssignCourier(Courier courier)
    {
        ArgumentNullException.ThrowIfNull(courier);

        if (Status != DeliveryStatus.Created)
            throw new InvalidOperationException(
                "Courier can only be assigned to a created order.");

        Courier = courier;
        Status = DeliveryStatus.CourierAssigned;

        DomainLogger.Logger(
            $"Order #{Id}: Courier {courier.Name} assigned.");
    }

    public void StartDelivery()
    {
        if (Status != DeliveryStatus.CourierAssigned)
            throw new InvalidOperationException(
                "Courier must be assigned first.");

        if (_parcels.Count == 0)
            throw new InvalidOperationException(
                "Order must contain at least one parcel.");

        Status = DeliveryStatus.InTransit;

        DomainLogger.Logger(
            $"Order #{Id}: Delivery started.");
    }

    public void CompleteDelivery()
    {
        if (Status != DeliveryStatus.InTransit)
            throw new InvalidOperationException(
                "Delivery must be in transit.");

        Status = DeliveryStatus.Delivered;

        DomainLogger.Logger(
            $"Order #{Id}: Delivery completed.");

        DeliveryCompleted?.Invoke(this, this);
    }

    public void Cancel()
    {
        if (Status == DeliveryStatus.Delivered)
            throw new InvalidOperationException(
                "Delivered order cannot be cancelled.");

        if (Status == DeliveryStatus.Cancelled)
            throw new InvalidOperationException(
                "Delivery is already cancelled.");

        Status = DeliveryStatus.Cancelled;
    }

    public decimal CalculateDeliveryCost(
        IDeliveryMethod method)
    {
        ArgumentNullException.ThrowIfNull(method);

        if (_parcels.Count == 0)
            throw new InvalidOperationException(
                "Order must contain at least one parcel.");

        return method.CalculateCost(TotalWeight);
    }

    public string GetStatusDescription()
    {
        return Status switch
        {
            DeliveryStatus.Created => "Order created",
            DeliveryStatus.CourierAssigned => "Courier assigned",
            DeliveryStatus.InTransit => "Order is in transit",
            DeliveryStatus.Delivered => "Order delivered",
            DeliveryStatus.Cancelled => "Order cancelled",
            _ => "Unknown status"
        };
    }

    public string GetDeliveryCategory()
    {
        return this switch
        {
            {
                Status: DeliveryStatus.InTransit,
                DeliveryMethod: ExpressDelivery
            } => "PriorityDelivery",

            _ => "RegularDelivery"
        };
    }
}