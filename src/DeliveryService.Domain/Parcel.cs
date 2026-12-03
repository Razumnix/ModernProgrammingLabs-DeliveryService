namespace DeliveryService.Domain;

public class Parcel
{
    public int Id { get; }
    public string Description { get; }
    public decimal Weight { get; }

    public Parcel(int id, string description, decimal weight)
    {
        if (id <= 0)
            throw new ArgumentException(
                "Parcel ID must be positive.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException(
                "Description cannot be empty.");

        if (weight <= 0)
            throw new ArgumentException(
                "Weight must be greater than zero.");

        Id = id;
        Description = description;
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