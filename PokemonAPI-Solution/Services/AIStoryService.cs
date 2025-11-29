using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Microsoft.Extensions.Caching.Memory;

using PokePokemonAPI_SolutionmonApi.Interfaces;
using OpenAI.Chat;
using OpenAI;


namespace PokemonAPI_Solution.Services
{
    public class AIStoryService : IAIStoryService
    {
        private readonly ILogger<AIStoryService> _logger;
        private readonly string _apiKey;
        private readonly string _deploymentName;
        private readonly IMemoryCache _cache;
        private readonly AsyncRetryPolicy _retryPolicy;
        private readonly AsyncCircuitBreakerPolicy _circuitBreaker;
        private readonly MemoryCacheEntryOptions _cacheOptions;

        public AIStoryService(
            IConfiguration configuration, 
            ILogger<AIStoryService> logger,
            IMemoryCache cache)
        {
            _logger = logger;
            _cache = cache;
            _apiKey = configuration["OpenAI:ApiKey"] 
                ?? throw new ArgumentNullException("OpenAI:ApiKey is not configured");
            _deploymentName = configuration["OpenAI:DeploymentName"] 
                ?? "gpt-3.5-turbo";

            // Configure retry policy with exponential backoff
            _retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(
                    3, 
                    retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    (exception, timeSpan, retryCount, context) =>
                    {
                        _logger.LogWarning(exception, "Retry {RetryCount} after {TimeSpan}ms due to: {Message}", 
                            retryCount, timeSpan.TotalMilliseconds, exception.Message);
                    });

            // Configure circuit breaker
            _circuitBreaker = Policy
                .Handle<Exception>()
                .CircuitBreakerAsync(
                    exceptionsAllowedBeforeBreaking: 5,
                    durationOfBreak: TimeSpan.FromMinutes(5),
                    onBreak: (ex, breakDelay) =>
                    {
                        _logger.LogWarning(ex, "Circuit broken for {BreakDelay}ms", breakDelay.TotalMilliseconds);
                    },
                    onReset: () =>
                    {
                        _logger.LogInformation("Circuit reset");
                    });

            // Configure cache options (30 minutes sliding expiration, 1 hour absolute expiration)
            _cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(30))
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));


        }

        public async Task<string> GeneratePokemonStoryAsync(string pokemonName)
        {
            if (string.IsNullOrWhiteSpace(pokemonName))
            {
                throw new ArgumentException("Pokemon name cannot be empty", nameof(pokemonName));
            }

            var cacheKey = $"story_{pokemonName.ToLowerInvariant()}";

            // Try to get from cache first
            if (_cache.TryGetValue(cacheKey, out string cachedStory))
            {
                _logger.LogDebug("Returning cached story for {PokemonName}", pokemonName);
                return cachedStory;
            }

            try
            {
                var story = await _circuitBreaker.ExecuteAsync(() => 
                    _retryPolicy.ExecuteAsync(() => 
                        GenerateStoryInternalAsync(pokemonName)));

                // Cache the successful response
                _cache.Set(cacheKey, story, _cacheOptions);
                
                return story;
            }
            catch (BrokenCircuitException ex)
            {
                _logger.LogError(ex, "Circuit is open. Service unavailable for {PokemonName}", pokemonName);
                throw new InvalidOperationException("The story service is currently unavailable. Please try again later.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating story for {PokemonName}", pokemonName);
                throw;
            }
        }

        private async Task<string> GenerateStoryInternalAsync(string pokemonName)
        {
            

         

            _logger.LogInformation("Generating new story for {PokemonName}", pokemonName);

            var client = new OpenAIClient(_apiKey);


            //var chatCompletionsOptions = new ChatCompletionOptions()
            //{



            //    //Messages =
            //    //{
            //    //    new ChatMessage(ChatMessageRole.System,
            //    //        "You are a creative storyteller who writes short, engaging stories about Pokemon."),

            //    //    new ChatMessage(ChatMessageRole.User, $"Write a creative, family-friendly story (max 500 characters) about the Pokemon {pokemonName}."),
            //    //},

            //    //MaxTokens = 300,
            //    //Temperature = 0.7f,
            //};

            //var story = (await client.GetChatCompletionsAsync(
            //    _deploymentName,
            //    chatCompletionsOptions)).Value.Choices[0].Message.Content.Trim();

            //_logger.LogDebug("Generated story for {PokemonName}: {Story}", pokemonName, story);
            // return story;
            return null;
        }
    }
}
