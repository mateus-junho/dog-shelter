using DogShelter.Domain.Enums;

namespace DogShelter.Application.Models.Dogs;

public record GetDogsResponseModel(Guid Id, string Name, string Breed, decimal AverageHeight, DogSize Size);