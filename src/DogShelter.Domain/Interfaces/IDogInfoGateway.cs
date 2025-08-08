using DogShelter.Domain.Entities;

namespace DogShelter.Domain.Interfaces;

public interface IDogInfoGateway
{
    Task<Breed?> GetBreedByNameAsync(string breed);
}
