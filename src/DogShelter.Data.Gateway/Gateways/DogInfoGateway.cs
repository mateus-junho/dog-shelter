using System.Text.Json;
using DogShelter.Data.Gateway.Mappers;
using DogShelter.Data.Gateway.Responses;
using DogShelter.Domain.Interfaces;
using DogShelter.Domain.ValueObjects;

namespace DogShelter.Data.Gateway.Gateways;

public class DogInfoGateway(HttpClient httpClient) : IDogInfoGateway
{
    public async Task<Breed?> GetBreedByNameAsync(string breed)
    {
        var response = await httpClient.GetAsync($"breeds/search?q={breed}");

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadAsStringAsync();

        var breedResponse = JsonSerializer.Deserialize<IEnumerable<BreedResponse>>(result);

        return breedResponse?.FirstOrDefault().ToDomainModel();
    }
}
