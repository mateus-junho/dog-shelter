using DogShelter.Domain.Entities;
using DogShelter.Domain.Enums;

namespace DogShelter.Domain.Interfaces;

public interface IDogRepository
{
    void AddDog(Dog dog);

    IReadOnlyCollection<Dog> GetDogs(DogSize? size, string? breed, IReadOnlyCollection<string> temperaments);
}
