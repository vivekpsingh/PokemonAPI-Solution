using System.Threading.Tasks;

namespace PokePokemonAPI_SolutionmonApi.Interfaces
{
    // =======================================================
    // Title : GeneratePokemonStoryAsync//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-18
    // Modified Date:NA
    // Summary:GeneratePokemonStoryAsync ///======================
    public interface IAIStoryService
    {
        Task<string> GeneratePokemonStoryAsync(string pokemonName);
    }
}
