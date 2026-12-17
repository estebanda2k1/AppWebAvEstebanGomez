using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// REST controller exposing CRUD operations over the [TBL_SONG] table.
/// Route: api/Songs
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SongsController : ControllerBase
{
    private readonly ISongService _songService;

    // The service is injected through the constructor by the DI container.
    public SongsController(ISongService songService)
    {
        _songService = songService;
    }

    /// <summary>
    /// GET api/Songs
    /// Returns every song in the table.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Song>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Song>>> GetAll()
    {
        var songs = await _songService.GetAllAsync();
        return Ok(songs);
    }

    /// <summary>
    /// GET api/Songs/{id}
    /// Returns a single song by its ID, or 404 if it does not exist.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id)
    {
        var song = await _songService.GetByIdAsync(id);
        if (song is null)
        {
            return NotFound(new { message = $"Song with ID {id} was not found." });
        }

        return Ok(song);
    }

    /// <summary>
    /// POST api/Songs
    /// Creates a new song and returns 201 with the created resource.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Song), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create([FromBody] Song song)
    {
        // ModelState is validated automatically by [ApiController] (e.g. required fields, max lengths).
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var created = await _songService.CreateAsync(song);

        // 201 Created with a Location header pointing to GET api/Songs/{id}.
        return CreatedAtAction(nameof(GetById), new { id = created.IdSong }, created);
    }

    /// <summary>
    /// PUT api/Songs/{id}
    /// Updates an existing song, or returns 404 if the ID does not exist.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] Song song)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _songService.UpdateAsync(id, song);
        if (!updated)
        {
            return NotFound(new { message = $"Song with ID {id} was not found." });
        }

        return NoContent();
    }

    /// <summary>
    /// DELETE api/Songs/{id}
    /// Deletes a song by its ID, or returns 404 if it does not exist.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _songService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Song with ID {id} was not found." });
        }

        return NoContent();
    }
}
