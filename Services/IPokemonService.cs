using PokedexApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PokedexApi.Services
{
    public interface IPokemonService
    {
        Task<List<Pokemon>> GetAllPokemonsAsync();
        Task<Pokemon?> GetPokemonByIdAsync(int id);
    }
}