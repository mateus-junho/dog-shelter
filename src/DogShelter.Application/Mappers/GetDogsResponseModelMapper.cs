using System.Collections.Generic;
using DogShelter.Application.Models.Dogs;
using DogShelter.Domain.Entities;

namespace DogShelter.Application.Mappers;

public static class GetDogsResponseModelMapper
{
    public static GetDogsResponseModel ToResponseModel(this Dog dog)
    {
        return new GetDogsResponseModel(
            dog.Id,
            dog.Name,
            dog.Breed.Name,
            dog.AverageHeight,
            dog.GetDogSize());
    }

    public static IReadOnlyCollection<GetDogsResponseModel> ToResponseModel(this IEnumerable<Dog> dogs)
    {
        return dogs.Select(dog => dog.ToResponseModel()).ToList();
    }
}
