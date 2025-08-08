using DogShelter.Data.Gateway.Responses;
using DogShelter.Domain.Entities;

namespace DogShelter.Data.Gateway.Mappers;

internal static class BreedMapper
{
    internal static Breed? ToDomainModel(this BreedResponse? breedResponse)
    {
        if (breedResponse is null)
        {
            return null;
        }

        return new Breed(
            breedResponse.Id,
            breedResponse.Name,
            breedResponse.Height.Metric,
            breedResponse.Temperament?.Split(",").Select(t => t.Trim()).ToList());
    }
}
