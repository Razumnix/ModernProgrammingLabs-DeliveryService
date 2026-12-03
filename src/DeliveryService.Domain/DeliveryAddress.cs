namespace DeliveryService.Domain;

public record DeliveryAddress
{
    public string City { get; }
    public string Street { get; }
    public string Building { get; }
    public string? Apartment { get; }

    public DeliveryAddress(
        string City,
        string Street,
        string Building,
        string? Apartment = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(City);
        ArgumentException.ThrowIfNullOrWhiteSpace(Street);
        ArgumentException.ThrowIfNullOrWhiteSpace(Building);

        if (Apartment is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(
                Apartment);
        }

        this.City = City.Trim();
        this.Street = Street.Trim();
        this.Building = Building.Trim();
        this.Apartment = Apartment?.Trim();
    }

    public override string ToString()
    {
        return Apartment is null
            ? $"{City}, {Street}, {Building}"
            : $"{City}, {Street}, {Building}, apt. {Apartment}";
    }
}