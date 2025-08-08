using System.ComponentModel.DataAnnotations;

namespace DogShelter.Application.Models.Dogs
{
    public class RegisterDogRequestModel
    {
        [Required]
        public string name { get; set; }

        [Required]
        public string breed { get; set; }
    }
}
