using System.Collections.Generic;
using System.Linq;

namespace PokemonAPI_Solution.DataTransfer
{
    // ==================================================
    // Title : PokemonListResponse//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-18
    // Modified Date:NA
    // Summary:PokemonListResponse and search query
    // =================================================

    #region PokemonListResponse
    public class PokemonListResponse
    {
        public string Name { get; set; }
        public int Order { get; set; }
        public string Abilities { get; set; }
        public string Type { get; set; }

        public static PokemonListResponse FromPokemon(Models.Pokemon pokemon)
        {
            return new PokemonListResponse
            {
                Name = pokemon.Name,
                Order = pokemon.Order,
                Abilities = string.Join(", ", pokemon.Abilities?.Select(a => a.Ability.Name) ?? new List<string>()),
                Type = pokemon.Types?.FirstOrDefault()?.Type.Name ?? "unknown"
            };
        }
    }
    #endregion
}
