namespace DeliveryService.Domain;

public class Customer
{
    public int Id { get; init; }

    public required string Name { get; init; }

    public required string Phone { get; init; }

    public string? Email { get; init; }
}