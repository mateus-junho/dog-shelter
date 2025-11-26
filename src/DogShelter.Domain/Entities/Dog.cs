using DogShelter.Domain.Enums;
using DogShelter.Domain.ValueObjects;

namespace DogShelter.Domain.Entities;

public class Dog
{
    private const int SmallSizeLimit = 35;

    private const int LargeSizeStart = 55;

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public Breed Breed { get; private set; }

    public decimal AverageHeight { get; private set; }

    public Dog(string name, Breed breed)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        }

        if (breed is null)
        {
            throw new ArgumentException("Breed cannot be null.", nameof(breed));
        }

        Id = Guid.NewGuid();
        Name = name;
        Breed = breed;
        AverageHeight = breed.GetAverageHeight();
    }

    public DogSize GetDogSize()
    {
        if (AverageHeight < SmallSizeLimit)
        {
            return DogSize.Small;
        }

        if (AverageHeight > LargeSizeStart)
        {
            return DogSize.Large;
        }

        return DogSize.Medium;
    }
}
