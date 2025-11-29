using System.Collections.Generic;

namespace PokemonAPI_Solution.Models
{
    // =======================================================
    // Title : Pokemon Class//
    // Author: Vivek Pratap Singh
    // Date  : 2025-11-18
    // Modified Date:NA
    // Summary:Pokemon Data Model Class ///===========================
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public List<PokemonAbility> Abilities { get; set; }
        public List<PokemonType> Types { get; set; }
        public Sprites Sprites { get; set; }

    }

    public class PokemonAbility
    {
        public Ability Ability { get; set; }
        public bool IsHidden { get; set; }
        public int Slot { get; set; }
    }

    public class Ability
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }

    public class PokemonType
    {
        public int Slot { get; set; }
        public TypeDetail Type { get; set; }
    }

    public class TypeDetail
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }

    public class Sprites
    {
        public string FrontDefault { get; set; }
        public string BackDefault { get; set; }
    }
}
