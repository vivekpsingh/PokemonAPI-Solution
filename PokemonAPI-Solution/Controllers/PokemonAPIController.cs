using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PokemonAPI_Solution.DataTransfer;
using PokemonAPI_Solution.Interfaces;
using PokePokemonAPI_SolutionmonApi.Interfaces;

namespace PokemonAPI_Solution.Controllers
{

    // ===============================
    // Title : Controller Action Result and search//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-18
    // Modified Date:NA
    // Summary:Controller for managing Pokemon data and related operations
    // =================================================
     #region PokemonAPIController
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PokemonAPIController : ControllerBase
    {
        private readonly IPokemonService _pokemonService;
        //private readonly IAIStoryService _aiStoryService;
        private readonly ILogger<PokemonAPIController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="PokemonAPIController"/> class.
        /// </summary>
        /// <param name="pokemonService">The Pokemon API service.</param>
        /// <param name="aiStoryService">The AI story service.</param>
        /// <param name="logger">The logger.</param>
                       public PokemonAPIController(
            IPokemonService pokemonService,
            //IAIStoryService aiStoryService,
            ILogger<PokemonAPIController> logger)
      {
            _pokemonService = pokemonService ?? throw new ArgumentNullException(nameof(pokemonService));
          //  _aiStoryService = aiStoryService ?? throw new ArgumentNullException(nameof(aiStoryService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets a list of Pokemon with pagination support
        /// </summary>
        /// <param name="limit">Number of results to return (1-10)</param>
        /// <param name="offset">Offset for pagination</param>
        /// <returns>A list of Pokemon</returns>
        /// <response code="200">Returns the list of Pokemon</response>
        /// <response code="400">If the limit is invalid</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<IEnumerable<PokemonListResponse>>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<string>))]
                                                                                                                                        public async Task<ActionResult<ApiResponse<IEnumerable<PokemonListResponse>>>> GetPokemons(
            [FromQuery, Range(1, 10)] int limit = 10, 
            [FromQuery] int offset = 0)
        {
            _logger.LogInformation("Getting {Limit} pokemons with offset {Offset}", limit, offset);
            
            var pokemons = await _pokemonService.GetPokemonsAsync(limit, offset);
            return Ok(ApiResponse<IEnumerable<PokemonListResponse>>.SuccessResponse(pokemons));
        }

        /// <summary>
        /// Searches for a Pokemon by name or ID
        /// </summary>
        /// <param name="query">The name or ID of the Pokemon to search for</param>
        /// <returns>The Pokemon details if found</returns>
        /// <response code="200">Returns the Pokemon details</response>
        /// <response code="400">If the query is empty</response>
        /// <response code="404">If the Pokemon is not found</response>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<PokemonSearchResponse>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<string>))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiResponse<string>))]
        public async Task<ActionResult<ApiResponse<PokemonSearchResponse>>> SearchPokemon(
            [FromQuery, Required] string query)
        {
            _logger.LogInformation("Searching for pokemon: {Query}", query);
            
            var result = await _pokemonService.SearchPokemonAsync(query);
            if (result == null)
            {
                return NotFound(ApiResponse<PokemonSearchResponse>.ErrorResponse($"Pokemon '{query}' not found"));
            }

            return Ok(ApiResponse<PokemonSearchResponse>.SuccessResponse(result));
        }

        /// <summary>
        /// Generates a short story about a specific Pokemon using AI
        /// </summary>
        /// <param name="name">The name of the Pokemon</param>
        /// <returns>A short story about the Pokemon</returns>
        /// <response code="200">Returns the generated story</response>
        /// <response code="400">If the Pokemon name is invalid</response>
        /// <response code="503">If the AI service is unavailable</response>
        [HttpGet("{name}/story")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<string>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiResponse<string>))]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable, Type = typeof(ApiResponse<string>))]
        public async Task<ActionResult<ApiResponse<string>>> GetPokemonStory(
            [FromRoute, Required, MinLength(2)] string name)
        {
            _logger.LogInformation("Generating story for Pokemon: {Name}", name);
            return null;
            //try
            //{
            //    var story = await _aiStoryService.GeneratePokemonStoryAsync(name);
            //    return Ok(ApiResponse<string>.SuccessResponse(story, $"Story about {name}"));
            //}
            //catch (InvalidOperationException ex) when (ex.Message.Contains("unavailable"))
            //{
            //    _logger.LogWarning("AI service unavailable for {PokemonName}", name);
            //    return StatusCode(
            //        StatusCodes.Status503ServiceUnavailable,
            //        ApiResponse<string>.ErrorResponse("The story generation service is currently unavailable. Please try again later."));
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Unexpected error generating story for {PokemonName}", name);
            //    return StatusCode(
            //        StatusCodes.Status500InternalServerError,
            //        ApiResponse<string>.ErrorResponse("An unexpected error occurred while generating the story."));
            //}
        }
    }

    #endregion
}
