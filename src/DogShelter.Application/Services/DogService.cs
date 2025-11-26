using DogShelter.Application.Interfaces;
using DogShelter.Application.Mappers;
using DogShelter.Application.Models.Dogs;
using DogShelter.Domain.Entities;
using DogShelter.Domain.Enums;
using DogShelter.Domain.Interfaces;

namespace DogShelter.Application.Services;

public class DogService(IDogRepository dogRepository, IDogInfoGateway dogInfoGateway) : IDogService
{
    public async Task RegisterDog(RegisterDogRequestModel requestModel)
    {
        var breed = await dogInfoGateway.GetBreedByNameAsync(requestModel.Breed);

        if (breed is null)
        {
            throw new ArgumentException($"Breed '{requestModel.Breed}' not found.", nameof(requestModel.Breed));
        }

        Dog dog = new(requestModel.Name, breed);

        dogRepository.AddDog(dog);
    }

    public async Task<IReadOnlyCollection<GetDogsResponseModel>> GetDogs(DogSize? size, string? breed, IReadOnlyCollection<string> temperaments)
    {
        if (!string.IsNullOrWhiteSpace(breed))
        {
            var breedInfo = await dogInfoGateway.GetBreedByNameAsync(breed);

            if (breedInfo is null)
            {
                return new List<GetDogsResponseModel>();
            }

            breed = breedInfo.Name; // Normalize breed name to the one used in the repository
        }

        var dogs = dogRepository.GetDogs(size, breed, temperaments);

        return dogs.ToResponseModel();
    }
}
