using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Implementation of ISongService using Entity Framework Core.
/// Registered in Program.cs with AddScoped&lt;ISongService, SongService&gt;().
/// </summary>
public class SongService : ISongService
{
    private readonly AppDbContext _context;

    // The DbContext is injected by the DI container (scoped per HTTP request).
    public SongService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Song>> GetAllAsync()
    {
        // AsNoTracking: read-only query, no change tracking needed (faster and less memory).
        return await _context.Songs.AsNoTracking().ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Song?> GetByIdAsync(int id)
    {
        return await _context.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.IdSong == id);
    }

    /// <inheritdoc />
    public async Task<Song> CreateAsync(Song song)
    {
        _context.Songs.Add(song);
        // SaveChangesAsync persists the INSERT and fills song.IdSong with the IDENTITY value.
        await _context.SaveChangesAsync();
        return song;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, Song song)
    {
        // First check that the row exists; otherwise return false so the controller can answer 404.
        var existing = await _context.Songs.FirstOrDefaultAsync(s => s.IdSong == id);
        if (existing is null)
        {
            return false;
        }

        // Copy only the editable fields; the primary key is never changed by the client.
        existing.SongName = song.SongName;
        existing.SongPath = song.SongPath;
        existing.Plays = song.Plays;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Songs.FirstOrDefaultAsync(s => s.IdSong == id);
        if (existing is null)
        {
            return false;
        }

        _context.Songs.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
