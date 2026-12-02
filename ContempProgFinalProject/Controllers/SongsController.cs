using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class SongsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SongsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Song>>> GetSongs(
        [FromQuery] int? id)
    {
        if (id is null or 0)
        {
            return await _context.Songs
                .OrderBy(s => s.Id)
                .Take(5)
                .ToListAsync();
        }

        var song = await _context.Songs.FindAsync(id.Value);

        if (song is null)
        {
            return NotFound($"Song with ID {id.Value} was not found.");
        }

        return Ok(new List<Song> { song });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Song>> GetSongById(int id)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song is null)
        {
            return NotFound();
        }

        return Ok(song);
    }

    [HttpPost]
    public async Task<ActionResult<Song>> CreateSong(
        [FromBody] Song song)
    {
        song.Id = 0;

        _context.Songs.Add(song);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetSongById),
            new { id = song.Id },
            song);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSong(
        int id,
        [FromBody] Song updatedSong)
    {
        if (id != updatedSong.Id)
        {
            return BadRequest("Route ID does not match the Song ID.");
        }

        var existingSong = await _context.Songs.FindAsync(id);

        if (existingSong is null)
        {
            return NotFound();
        }

        existingSong.Title = updatedSong.Title;
        existingSong.Artist = updatedSong.Artist;
        existingSong.Genre = updatedSong.Genre;
        existingSong.Album = updatedSong.Album;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSong(int id)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song is null)
        {
            return NotFound();
        }

        _context.Songs.Remove(song);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}