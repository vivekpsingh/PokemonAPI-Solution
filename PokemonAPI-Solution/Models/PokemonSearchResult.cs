using System.Collections.Generic;

namespace PokemonAPI_Solution.Models;

public class PokemonSearchResult
{
    public List<PokemonDetailDto> Results { get; set; } = new();
}
