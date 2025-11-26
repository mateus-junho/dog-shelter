using System.ComponentModel.DataAnnotations;

namespace DogShelter.Application.Models.Dogs;

public record RegisterDogRequestModel(string Name, string Breed);
