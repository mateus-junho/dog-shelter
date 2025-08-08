using DogShelter.Domain.Exceptions;

namespace DogShelter.Domain.Entities;

public class Breed(int id, string name, string heightRange, IReadOnlyCollection<string>? temperament)
{
    public int Id { get; private set; } = id;

    public string Name { get; private set; } = name;

    public string HeightRange { get; private set; } = heightRange;

    public IReadOnlyCollection<string> Temperament { get; private set; } = temperament ?? new List<string>();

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
