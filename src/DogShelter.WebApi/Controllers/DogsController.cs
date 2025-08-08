using System.Collections.Generic;
using System.Net;
using DogShelter.Application.Interfaces;
using DogShelter.Application.Models.Dogs;
using DogShelter.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DogShelter.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
[ApiConventionType(typeof(DefaultApiConventions))]
public class DogsController(IDogService dogService) : ControllerBase
{

    [HttpPost]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> RegisterDogAsync(RegisterDogRequestModel model)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(model.name) || string.IsNullOrWhiteSpace(model.breed))
            {
                return BadRequest("Invalid dog registration data."); // fail fast validation
            }

            await dogService.RegisterDog(model);

            return Created(string.Empty, null);
        }
        catch(ArgumentException ex)
        {
            return BadRequest(ex.Message); // return specific error message
        }
        catch (Exception ex)
        {
            // Log the exception here
            return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
        }
    }

    [HttpGet]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> GetDog([FromQuery] DogSize? size, [FromQuery] string? breed, [FromQuery] IReadOnlyCollection<string>? temperaments)
    {
        //try
        //{
            temperaments ??= new List<string>();
            var dogs = await dogService.GetDogs(size, breed, temperaments);

            if (!dogs.Any())
            {
                return NotFound($"No dog found");
            }

            return Ok(dogs);
        //}
        //catch (Exception ex)
        //{
        //    // Log the exception here
        //    return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
        //}
    }
}
