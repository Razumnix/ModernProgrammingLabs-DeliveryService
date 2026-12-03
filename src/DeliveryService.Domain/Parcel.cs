namespace DeliveryService.Domain;

public class Parcel
{
    public int Id { get; }
    public string Description { get; }
    public decimal Weight { get; }

    public Parcel(int id, string description, decimal weight)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        if (weight <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(weight),
                weight,
                "Weight must be greater than zero.");

        Id = id;
        Description = description.Trim();
        Weight = weight;
    }

    public string GetParcelCategory()
    {
        return Weight switch
        {
            <= 2m => "Small",
            <= 10m => "Medium",
            _ => "Heavy"
        };
    }
}