namespace DeliveryService.Domain;

public class Customer
{
    public int Id { get; }
    public string Name { get; }
    public string PhoneNumber { get; }

    public Customer(int id, string name, string phoneNumber)
    {
        if (id <= 0)
            throw new ArgumentException("Customer ID must be positive.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name cannot be empty.");

        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number cannot be empty.");

        Id = id;
        Name = name;
        PhoneNumber = phoneNumber;
    }
}