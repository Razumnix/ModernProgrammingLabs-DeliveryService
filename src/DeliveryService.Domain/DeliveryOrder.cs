namespace DeliveryService.Domain;

public class DeliveryOrder
{
    private readonly List<Parcel> _parcels = [];

    public int Id { get; }
    public Customer Customer { get; }
    public string DeliveryAddress { get; }
    public Courier? Courier { get; private set; }
    public DeliveryStatus Status { get; private set; }

    public IReadOnlyCollection<Parcel> Parcels =>
        _parcels.AsReadOnly();

    public decimal TotalWeight =>
        _parcels.Sum(parcel => parcel.Weight);

    public DeliveryOrder(
        int id,
        Customer customer,
        string deliveryAddress)
    {
        if (id <= 0)
            throw new ArgumentException(
                "Order ID must be positive.");

        ArgumentNullException.ThrowIfNull(customer);

        if (string.IsNullOrWhiteSpace(deliveryAddress))
            throw new ArgumentException(
                "Delivery address cannot be empty.");

        Id = id;
        Customer = customer;
        DeliveryAddress = deliveryAddress;
        Status = DeliveryStatus.New;
    }

    public void AddParcel(Parcel parcel)
    {
        ArgumentNullException.ThrowIfNull(parcel);

        if (Status != DeliveryStatus.New)
            throw new InvalidOperationException(
                "Parcels can only be added to a new order.");

        if (_parcels.Any(p => p.Id == parcel.Id))
            throw new InvalidOperationException(
                "Parcel already exists in this order.");

        _parcels.Add(parcel);
    }

    public void AssignCourier(Courier courier)
    {
        ArgumentNullException.ThrowIfNull(courier);

        if (Status != DeliveryStatus.New)
            throw new InvalidOperationException(
                "Courier can only be assigned to a new order.");

        Courier = courier;
    }

    public void StartDelivery()
    {
        if (Status != DeliveryStatus.New)
            throw new InvalidOperationException(
                "Only a new order can be started.");

        if (Courier is null)
            throw new InvalidOperationException(
                "Courier must be assigned first.");

        if (_parcels.Count == 0)
            throw new InvalidOperationException(
                "Order must contain at least one parcel.");

        Status = DeliveryStatus.InProgress;
    }

    public void CompleteDelivery()
    {
        if (Status != DeliveryStatus.InProgress)
            throw new InvalidOperationException(
                "Delivery must be in progress.");

        Status = DeliveryStatus.Completed;
    }

    public void Cancel()
    {
        if (Status == DeliveryStatus.Completed)
            throw new InvalidOperationException(
                "Completed delivery cannot be cancelled.");

        if (Status == DeliveryStatus.Cancelled)
            throw new InvalidOperationException(
                "Delivery is already cancelled.");

        Status = DeliveryStatus.Cancelled;
    }
    public decimal CalculateDeliveryCost(IDeliveryMethod method)
    {
        ArgumentNullException.ThrowIfNull(method);

        if (_parcels.Count == 0)
            throw new InvalidOperationException(
                "Order must contain at least one parcel.");

        return method.CalculateCost(TotalWeight);
    }
}