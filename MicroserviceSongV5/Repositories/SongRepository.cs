using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Repositories;

/// <summary>
/// Entity Framework Core implementation of ISongRepository.
/// Handles all database operations against TBL_SONG.
/// </summary>
public class SongRepository : ISongRepository
{
    private readonly SongDbContext _context;

    /// <summary>
    /// DbContext is injected through dependency injection.
    /// </summary>
    public SongRepository(SongDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Song>> GetAllAsync()
    {
        // AsNoTracking: read-only query, no need for change tracking.
        return await _context.Songs.AsNoTracking().ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Song?> GetByIdAsync(int id)
    {
        // FindAsync returns null when the record does not exist.
        return await _context.Songs.FindAsync(id);
    }

    /// <inheritdoc />
    public async Task<Song> CreateAsync(Song song)
    {
        _context.Songs.Add(song);
        await _context.SaveChangesAsync();
        return song;
    }

    /// <inheritdoc />
    public async Task<Song?> UpdateAsync(int id, Song song)
    {
        // First check whether the song exists.
        var existing = await _context.Songs.FindAsync(id);
        if (existing is null)
        {
            return null;
        }

        // Only the mutable fields are copied; ID_SONG is never modified.
        existing.SongName = song.SongName;
        existing.SongPath = song.SongPath;
        existing.Plays = song.Plays;

        await _context.SaveChangesAsync();
        return existing;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Songs.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        _context.Songs.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
