namespace DeliveryService.Domain;

public record DeliveryAddress(
    string City,
    string Street,
    string Building,
    string? Apartment = null)
{
    public override string ToString()
    {
        return Apartment is null
            ? $"{City}, {Street}, {Building}"
            : $"{City}, {Street}, {Building}, apt. {Apartment}";
    }
}