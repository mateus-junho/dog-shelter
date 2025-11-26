using DogShelter.Domain.Exceptions;
using DogShelter.Domain.ValueObjects;

namespace DogShelter.Domain.Tests.ValueObjects
{
    public class BreedTests
    {
        [Theory]
        [InlineData("50-60", 55)]
        [InlineData("10-20", 15)]
        [InlineData("40-50", 45)]
        [InlineData("25-35", 30)]
        [InlineData("60-70", 65)]
        public void GetAverageHeight_ValidHeightRange_ReturnsCorrectAverage(string heightRange, int expectedAverage)
        {
            var breed = new Breed("Test", heightRange, null);

            var result = breed.GetAverageHeight();

            Assert.Equal(expectedAverage, result);
        }

        [Theory]
        [InlineData("invalid")]
        [InlineData("")]
        [InlineData("abc-def")]
        [InlineData("50-")]
        [InlineData("-60")]
        public void GetAverageHeight_InvalidHeightRange_ThrowsDomainException(string invalidHeightRange)
        {
            var breed = new Breed("Test", invalidHeightRange, null);

            var exception = Assert.Throws<DomainException>(() => breed.GetAverageHeight());
            Assert.Equal("Invalid breed height range was found.", exception.Message);
            Assert.NotNull(exception.InnerException);
        }
    }
}
