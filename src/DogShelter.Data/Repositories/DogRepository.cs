using System.Collections.Generic;
using DogShelter.Domain.Entities;
using DogShelter.Domain.Enums;
using DogShelter.Domain.Interfaces;

namespace DogShelter.Data.Repositories;

public class DogRepository : IDogRepository
{
    private readonly List<Dog> Dogs = [];

    public void AddDog(Dog dog)
    {
        if (dog == null)
        {
            throw new ArgumentNullException(nameof(dog), "Dog cannot be null");
        }

        Dogs.Add(dog);
    }

    public IReadOnlyCollection<Dog> GetDogs(DogSize? size, string? breed, IReadOnlyCollection<string> temperaments)
    {
        return Dogs.Where(d => 
            (size is null || d.GetDogSize() == size) &&
            (string.IsNullOrWhiteSpace(breed) || string.Equals(d.Breed.Name, breed, StringComparison.OrdinalIgnoreCase)) &&
            (!temperaments.Any() || temperaments.All(temperament => d.Breed.Temperament.Contains(temperament))))
            .ToList();
    }
}
