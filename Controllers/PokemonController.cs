[ApiController]
[Route("api/[controller]")]
public class PokemonController : ControllerBase
{
    private readonly IPokemonService _service;

    public PokemonController(IPokemonService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pokemons = await _service.GetAllPokemonsAsync();
        return Ok(pokemons);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pokemon = await _service.GetPokemonByIdAsync(id);
        if (pokemon == null) return NotFound();
        return Ok(pokemon);
    }
}