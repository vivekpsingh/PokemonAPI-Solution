namespace PokemonAPI_Solution.DataTransfer
{
    // =======================================================
    // Title : PokemonSearchResponse//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-18
    // Modified Date:NA
    // Summary:PokemonSearchResponse ///======================
    #region PokemonSearchResponse
    public class PokemonSearchResponse
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }

        public static PokemonSearchResponse FromPokemon(Models.Pokemon pokemon)
        {
            return new PokemonSearchResponse
            {
                Name = pokemon.Name,
                ImageUrl = pokemon.Sprites?.FrontDefault ?? string.Empty
            };
        }
    }

    #endregion
}
