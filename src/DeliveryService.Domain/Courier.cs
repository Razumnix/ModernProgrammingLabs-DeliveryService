namespace DeliveryService.Domain;

public class Courier
{
    public int Id { get; }
    public string Name { get; }
    public string PhoneNumber { get; }

    public Courier(int id, string name, string phoneNumber)
    {
        if (id <= 0)
            throw new ArgumentException("Courier ID must be positive.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Courier name cannot be empty.");

        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number cannot be empty.");

        Id = id;
        Name = name;
        PhoneNumber = phoneNumber;
    }
}