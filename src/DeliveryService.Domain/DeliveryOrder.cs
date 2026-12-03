namespace DeliveryService.Domain;

public class DeliveryOrder
{
    public int Id { get; }
    public Customer Customer { get; }
    public string DeliveryAddress { get; }
    public DeliveryStatus Status { get; private set; }

    public DeliveryOrder(
        int id,
        Customer customer,
        string deliveryAddress)
    {
        if (id <= 0)
            throw new ArgumentException("Order ID must be positive.");

        ArgumentNullException.ThrowIfNull(customer);

        if (string.IsNullOrWhiteSpace(deliveryAddress))
            throw new ArgumentException("Delivery address cannot be empty.");

        Id = id;
        Customer = customer;
        DeliveryAddress = deliveryAddress;
        Status = DeliveryStatus.New;
    }
}