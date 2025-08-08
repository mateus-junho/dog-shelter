using System.Text.Json.Serialization;

namespace DogShelter.Data.Gateway.Responses;

public class BreedResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("height")]
    public required BreedHeightResponse Height { get; set; }

    [JsonPropertyName("temperament")]
    public string? Temperament { get; set; }

    public class BreedHeightResponse
    {
        [JsonPropertyName("metric")]
        public required string Metric { get; set; }
    }
}
