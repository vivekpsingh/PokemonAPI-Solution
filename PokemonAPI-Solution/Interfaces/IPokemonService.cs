using System.Collections.Generic;
using System.Threading.Tasks;
using PokemonAPI_Solution.Models;
using PokemonAPI_Solution.DataTransfer;


namespace PokemonAPI_Solution.Interfaces
{
    // =======================================================
    // Title : IPokemonService//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-18
    // Modified Date:NA
    // Summary:IPokemonService ///======================
    public interface IPokemonService
    {
        Task<IEnumerable<PokemonListResponse>> GetPokemonsAsync(int limit = 10, int offset = 0);
        Task<PokemonSearchResponse> SearchPokemonAsync(string query);
    }
}
