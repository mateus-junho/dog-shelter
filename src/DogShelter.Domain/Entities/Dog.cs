using DogShelter.Domain.Enums;

namespace DogShelter.Domain.Entities
{
    public class Dog
    {
        private const int SmallSizeLimit = 35;

        private const int LargeSizeStart = 55;

        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public string Breed { get; private set; }

        public decimal AverageHeight { get; private set; }

        public IReadOnlyCollection<string> Temperaments { get; private set; }

        public Dog(string name, string breed, decimal averageHeight, IReadOnlyCollection<string> temperaments)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(breed))
            {
                throw new ArgumentException("Breed cannot be null or empty.", nameof(breed));
            }

            Id = Guid.NewGuid();
            Name = name;
            Breed = breed;
            AverageHeight = averageHeight;
            Temperaments = temperaments;
        }

        public DogSize GetDogSize()
        {
            if (AverageHeight < SmallSizeLimit)
            {
                return DogSize.Small;
            }

            if (AverageHeight > LargeSizeStart)
            {
                return DogSize.Large;
            }

            return DogSize.Medium;
        }
    }
}
