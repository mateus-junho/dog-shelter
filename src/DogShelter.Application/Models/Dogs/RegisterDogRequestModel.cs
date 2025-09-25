using System.ComponentModel.DataAnnotations;

namespace DogShelter.Application.Models.Dogs
{
    public class RegisterDogRequestModel
    {
        [Required]
        public string name { get; init; }

        [Required]
        public string breed { get; init; }
    }
}
