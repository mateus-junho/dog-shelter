# dog-shelter

## Specifications

We want to build a **REST API** for a dog shelter. Users will be able to register dogs in the system, and query available dogs by size category.

**Use in-memory storage**

   Do not setup a real database. Use static members or any in-memory storage library. Still, adding a persistancy solution shouldn't require a complete refactor of your project.

### Register a new dog

A user should be able to add a new dog to the system. The new dog request should include the dog's name and breed.

Before saving the dog in the in-memory storage, the service should find the dog's breed in the following public dog API:

    https://api.thedogapi.com/v1/breeds/search?q=canaan

This third-party API returns a metric height (minimum and maximum). You should calculate the average - in this example the average height is 54 (`(61+48)/2`).

```json
[
  {
    "weight": {
      "imperial": "35 - 55",
      "metric": "16 - 25"
    },
    "height": {
      "imperial": "19 - 24",
      "metric": "48 - 61"
    },
    "id": 66,
    "name": "Canaan Dog",
    "bred_for": "Guarding flocks and encampments",
    "breed_group": "Herding",
    "life_span": "12 - 14 years",
    "temperament": "Cautious, Devoted, Alert, Quick, Intelligent, Vigilant",
    "reference_image_id": ""
  }
]
```

The average height should be stored together with the dog name and breed.


### Find an available dog by size

A user should be able to find all dogs of a certain size category. The size categories are:

- Small: Smaller than 35cm
- Medium: Between 35cm and 55cm
- Large: Bigger than 55cm

For example, by querying all dogs of the small size category, I should see the dog Pugster in the response, if Pugster
was registered as a Pug breed.

### Write unit tests

Cover your code with unit tests as you see fit.


### Bonus: Find dogs by breed and temperament 

At this point users are able to find dogs by their size. Let's give them the ability to search for dogs by other criteria. There's no need to support multiple filter (e.g. size and breed) in the same request.

1. Add the capability to filter dogs by their breed.
2. Add the capability to filter dogs by their temperament. In the example above, requests for a dog with a temperament of "Vigilant" should return Canaan dogs. As you can see in the public dog API, each dog can have several temperaments.
