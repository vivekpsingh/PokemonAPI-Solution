namespace PokemonAPI_Solution.Configurations
{
    // ===============================
    // Title : Enable Caching Configuration file section//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-17
    // Modified Date:
    // Summary:Caching Configuration and setting classs 
    // ========================================

    #region CachingConfig
    public class CachingConfig
    {
        public bool Enabled { get; set; } = true;
        public int DefaultExpirationMinutes { get; set; } = 30;
    }
    #endregion
}
