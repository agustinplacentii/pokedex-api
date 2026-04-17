using Microsoft.EntityFrameworkCore;
using PokedexApi.Models;

public class PokemonService : IPokemonService
{
    private readonly AppDbContext _context;

    public PokemonService(AppDbContext context) => _context = context;

    public async Task<List<Pokemon>> GetAllPokemonsAsync() =>
        await _context.Pokemons
            .AsNoTracking()
            .ToListAsync();

    public async Task<Pokemon?> GetPokemonByIdAsync(int id) =>
        await _context.Pokemons
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
}