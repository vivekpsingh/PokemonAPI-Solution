using System;

namespace PokemonAPI_Solution.Configurations
{
    // ===============================
    // Title : Api Configuration file setting//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-17
    // Modified Date:
    // Summary:Configuration and setting classs 
    // ========================================
   #region PokeApiConfiguration
    public class PokeApiConfig
    {
        public string BaseUrl { get; set; } = "https://pokeapi.co/api/v2/";
        public int TimeoutSeconds { get; set; } = 30;
        public int MaxRetryAttempts { get; set; } = 3;
        public double CircuitBreakerThreshold { get; set; } = 0.5;
        public int CircuitBreakerDurationSeconds { get; set; } = 30;
    }
    #endregion
}
