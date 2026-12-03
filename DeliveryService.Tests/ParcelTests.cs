using DeliveryService.Domain;
using Xunit;

namespace DeliveryService.Tests;

public class ParcelTests
{
    [Fact]
    public void Constructor_ValidData_CreatesParcel()
    {
        var parcel = new Parcel(1, "Documents", 2m);

        Assert.Equal(1, parcel.Id);
        Assert.Equal("Documents", parcel.Description);
        Assert.Equal(2m, parcel.Weight);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidId_ThrowsException(int id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Parcel(id, "Documents", 2m));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_EmptyDescription_ThrowsException(
        string description)
    {
        Assert.Throws<ArgumentException>(
            () => new Parcel(1, description, 2m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_InvalidWeight_ThrowsException(
        int weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Parcel(1, "Documents", weight));
    }

    [Theory]
    [InlineData(1, "Small")]
    [InlineData(2, "Small")]
    [InlineData(5, "Medium")]
    [InlineData(10, "Medium")]
    [InlineData(15, "Heavy")]
    public void GetParcelCategory_ReturnsCorrectCategory(
        int weight, string expected)
    {
        var parcel = new Parcel(1, "Package", weight);

        Assert.Equal(expected, parcel.GetParcelCategory());
    }
}