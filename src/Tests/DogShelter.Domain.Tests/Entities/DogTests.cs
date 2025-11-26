using DogShelter.Domain.Entities;
using DogShelter.Domain.Enums;
using DogShelter.Domain.ValueObjects;

namespace DogShelter.Domain.Tests.Entities;

public class DogTests
{
    [Fact]
    public void Constructor_ValidArguments_ShouldSetProperties()
    {
        var breed = new Breed("Labrador", "50-60", new List<string> { "Friendly" });
        var dog = new Dog("Buddy", breed);

        Assert.Equal("Buddy", dog.Name);
        Assert.Equal(breed, dog.Breed);
        Assert.Equal(breed.GetAverageHeight(), dog.AverageHeight);
        Assert.NotEqual(Guid.Empty, dog.Id);
    }

    [Theory]
    [InlineData("10-20", DogSize.Small)]
    [InlineData("40-50", DogSize.Medium)]
    [InlineData("60-70", DogSize.Large)]
    public void GetDogSize_ReturnsCorrectSize(string heightRange, DogSize expectedSize)
    {
        var breed = new Breed("Test", heightRange, null);
        var dog = new Dog("TestDog", breed);

        Assert.Equal(expectedSize, dog.GetDogSize());
    }

    [Fact]
    public void Constructor_EmptyName_ThrowsArgumentException()
    {
        var breed = new Breed("Labrador", "50-60", null);
        Assert.Throws<ArgumentException>(() => new Dog("", breed));
    }

    [Fact]
    public void Constructor_NullBreed_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Dog("Buddy", null));
    }
}
