using DogShelter.Application.Models.Dogs;
using DogShelter.Domain.Entities;
using DogShelter.Domain.Enums;

namespace DogShelter.Application.Interfaces;

public interface IDogService
{
    Task RegisterDog(RegisterDogRequestModel requestModel);

    Task<IReadOnlyCollection<GetDogsResponseModel>> GetDogs(DogSize? size, string? breed, IReadOnlyCollection<string> temperaments);
}
