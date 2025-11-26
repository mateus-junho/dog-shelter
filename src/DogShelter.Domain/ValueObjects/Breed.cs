using DogShelter.Domain.Exceptions;

namespace DogShelter.Domain.ValueObjects;

public record Breed(string Name, string HeightRange, IReadOnlyCollection<string>? Temperament)
{
    public IReadOnlyCollection<string> Temperament { get; init; } = Temperament ?? new List<string>();

    public int GetAverageHeight()
    {
        try
        {
            var heightValues = HeightRange.Split("-").Select(h => Convert.ToInt32(h));

            return heightValues.Sum() / heightValues.Count();
        }
        catch (Exception e)
        {
            throw new DomainException("Invalid breed height range was found.", e);
        }
    }
}
