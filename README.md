                                                                                                                                                                                                                                                                                                                                    # Pokémon API

A .NET 8 Web API that serves as an intermediate service between clients and the PokeAPI. This API provides a simplified interface to search and retrieve Pokémon information.

## Features

- Get a list of Pokemon with basic information
- Search for Pokemon by name or ID
- Swagger/OpenAPI documentation
- Proper error handling and logging
- Asynchronous operations

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Your favorite IDE (Visual Studio 2022, VS Code, or JetBrains Rider)

## Getting Started


1. Open your browser and navigate to `https://localhost:5001` to access the Swagger UI.

## API Endpoints

### Get Pokemon List

```
GET /api/pokemon/list?limit={limit}
```

**Parameters:**
- `limit` (optional): Maximum number of Pokémon to return (default: 10)

**Example Response:**
```json
[
  {
    "name": "bulbasaur",
    "order": 1,
    "abilities": "overgrow, chlorophyll",
    "type": "grass"
  },
  ...
]
```

### Search Pokémon

```
GET /api/pokemon/search?name={name}
```
or
```
GET /api/pokemon/search?id={id}
```

**Parameters:**
- `name` (optional): Name of the Pokemon to search for
- `id` (optional): ID of the Pokemon to search for

**Example Response:**
```json
{
  "results": [
    {
      "name": "pikachu",
      "imgUrl": "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/25.png"
    }
  ]
}
```

## Error Handling

The API returns appropriate HTTP status codes for different scenarios:
- `200 OK`: Request was successful
- `400 Bad Request`: Invalid parameters provided
- `404 Not Found`: Pokémon not found
- `500 Internal Server Error`: An unexpected error occurred

## Logging

Logs are written to the console and can be configured in `appsettings.json`.

## Dependencies

- `Microsoft.Extensions.Http`: For HTTP client functionality
- `Swashbuckle.AspNetCore`: For API documentation
- `Newtonsoft.Json`: For JSON serialization/deserialization

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
