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
public class DogsController(IDogService dogService, ILogger<DogsController> logger) : ControllerBase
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
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unexpected error occurred while registering a dog.");
            return StatusCode((int)HttpStatusCode.InternalServerError, "Something went wrong.");
        }
    }

    [HttpGet]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> GetDog([FromQuery] DogSize? size, [FromQuery] string? breed, [FromQuery] IReadOnlyCollection<string>? temperaments)
    {
        try
        {
            temperaments ??= new List<string>();
            var dogs = await dogService.GetDogs(size, breed, temperaments);

            if (!dogs.Any())
            {
                return NotFound($"No dog found");
            }

            return Ok(dogs);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unexpected error occurred while retrieving dogs.");
            return StatusCode((int)HttpStatusCode.InternalServerError, "Something went wrong.");
        }
    }
}
