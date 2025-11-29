using Microsoft.Extensions.Logging;
using PokemonAPI_Solution.DataTransfer;
using PokemonAPI_Solution.Interfaces;
using PokemonAPI_Solution.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
                                                                                                                                                                      

namespace PokemonAPI_Solution.Services
{// =======================================================
    // Title : Pokemon Service//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-18
    // Modified Date:NA
    // Summary:Pokemon Service ///======================
    public class PokemonService : IPokemonService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PokemonService> _logger;
         private const string BaseUrl = "https://pokeapi.co/api/v2/";
        //private const string BaseUrl = "https://pokeapi.co/api/v2/pokemon/pikachu";
       // private const string BaseUrl = "https://pokeapi.co/docs/v2";
        public PokemonService(HttpClient httpClient, ILogger<PokemonService> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
         }

       
        public async Task<IEnumerable<PokemonListResponse>> GetPokemonsAsync(int limit = 10, int offset = 0)
        {
            try
            {
                // First, get the list of pokemon with basic info
               // var response = await _httpClient.GetStringAsync($"{BaseUrl}?limit={limit}&offset={offset}");             
               // var pokemonList = JsonSerializer.Deserialize<PokemonList>(response);
                // Read JSON file
                var jsonData = System.IO.File.ReadAllText("pokemon.json");
                var pokemons1 = JsonSerializer.Deserialize<List<Pokemon>>(jsonData);

                  // Get detailed info for each pokemon in parallel
                var pokemonTasks = pokemons1
                    
                    .Select(p => GetPokemonDetailsAsync(p.Name))
                    .ToList();

               // var pokemons = pokemons1;
                return pokemons1.Take(limit).ToList().Select(PokemonListResponse.FromPokemon);



            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching pokemons");
                throw;
            }

           
            

        }

        public async Task<PokemonSearchResponse> SearchPokemonAsync(string query)
        {
            try
            {
                //var pokemon = await GetPokemonDetailsAsync($"{BaseUrl}{query.ToLower()}");
                var jsonData = System.IO.File.ReadAllText("pokemon.json");
                var pokemons1 = JsonSerializer.Deserialize<List<Pokemon>>(jsonData);

                // Filter by name or ID
                int idQuery;
                bool isNumber = int.TryParse(query, out idQuery);

                List<Pokemon> filteredPokemons = pokemons1
                    .Where(p => p.Name.Equals(query, StringComparison.OrdinalIgnoreCase)
                                || (isNumber && p.Id == idQuery))
                    .ToList();

                // Return response
                return PokemonSearchResponse.FromPokemon(filteredPokemons.FirstOrDefault());
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Pokemon not found: {Query}", query);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching for pokemon: {Query}", query);
                throw;
            }
        }

        private async Task<Pokemon> GetPokemonDetailsAsync(string url)
        {
          //  var response = await _httpClient.GetStringAsync(url);
            var jsonData = System.IO.File.ReadAllText("pokemon.json");

            var pokemons1 = JsonSerializer.Deserialize<List<Pokemon>>(jsonData);
            
            return JsonSerializer.Deserialize<Pokemon>(jsonData, new JsonSerializerOptions
            {
               PropertyNameCaseInsensitive = true,


            });



        }
    }

    // Helper class for deserializing the list response
    public class PokemonList
    {
        public List<PokemonListItem> Results { get; set; }
    }

    public class PokemonListItem
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }
}
