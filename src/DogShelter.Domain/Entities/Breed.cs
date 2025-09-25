using DogShelter.Domain.Exceptions;

namespace DogShelter.Domain.Entities;

public class Breed(string name, string heightRange, IReadOnlyCollection<string>? temperament)
{
    public string Name { get; init; } = name;

    public string HeightRange { get; init; } = heightRange;

    public IReadOnlyCollection<string> Temperament { get; init; } = temperament ?? new List<string>();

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
