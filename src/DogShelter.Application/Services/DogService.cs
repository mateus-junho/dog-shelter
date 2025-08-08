using DogShelter.Application.Interfaces;
using DogShelter.Application.Models.Dogs;
using DogShelter.Domain.Entities;
using DogShelter.Domain.Enums;
using DogShelter.Domain.Interfaces;

namespace DogShelter.Application.Services;

public class DogService(IDogRepository dogRepository, IDogInfoGateway dogInfoGateway) : IDogService
{
    public async Task RegisterDog(RegisterDogRequestModel requestModel)
    {
        var breed = await dogInfoGateway.GetBreedByNameAsync(requestModel.breed);

        if (breed is null)
        {
            throw new ArgumentException($"Breed '{requestModel.breed}' not found.", nameof(requestModel.breed));
        }

        Dog dog = new(requestModel.name, breed.Name, breed.GetAverageHeight(), breed.Temperament);

        dogRepository.AddDog(dog);
    }

    public async Task<IReadOnlyCollection<Dog>> GetDogs(DogSize? size, string? breed, IReadOnlyCollection<string> temperaments)
    {
        if (!string.IsNullOrWhiteSpace(breed))
        {
            var breedInfo = await dogInfoGateway.GetBreedByNameAsync(breed);

            if (breedInfo is null)
            {
                return new List<Dog>();
            }

            breed = breedInfo.Name; // Normalize breed name to the one used in the repository
        }

        return dogRepository.GetDogs(size, breed, temperaments);
    }
}
