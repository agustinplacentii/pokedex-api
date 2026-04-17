using PokedexApi.Models;
using System.Linq;

namespace PokedexApi.Data
{
    public static class DataSeeder
    {
        public static void SeedData(AppDbContext context)
        {
            if (context.Pokemons.Any()) return;

            var pokemons = new[]
            {
                new Pokemon { Name = "Bulbasaur", Type_Id = 1, Height = 0.7f, Weight = 6.9f, Weakness = "Fire" },
                new Pokemon { Name = "Charmander", Type_Id = 2, Height = 0.6f, Weight = 8.5f, Weakness = "Water" },
                new Pokemon { Name = "Squirtle", Type_Id = 3, Height = 0.5f, Weight = 9.0f, Weakness = "Electric" },
                new Pokemon { Name = "Pikachu", Type_Id = 4, Height = 0.4f, Weight = 6.0f, Weakness = "Ground" },
                new Pokemon { Name = "Eevee", Type_Id = 5, Height = 0.3f, Weight = 6.5f, Weakness = "Fighting" }
            };

            context.Pokemons.AddRange(pokemons);
            context.SaveChanges();
        }
    }
}