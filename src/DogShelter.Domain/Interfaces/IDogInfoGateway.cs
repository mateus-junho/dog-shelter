using DogShelter.Domain.ValueObjects;

namespace DogShelter.Domain.Interfaces;

public interface IDogInfoGateway
{
    Task<Breed?> GetBreedByNameAsync(string breed);
}
