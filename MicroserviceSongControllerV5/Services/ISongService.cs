using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Service contract (interface) for song CRUD operations.
/// The controller depends on this abstraction, not on a concrete class.
/// </summary>
public interface ISongService
{
    /// <summary>Returns all songs in the table.</summary>
    Task<IEnumerable<Song>> GetAllAsync();

    /// <summary>Returns a single song by its primary key, or null if it does not exist.</summary>
    Task<Song?> GetByIdAsync(int id);

    /// <summary>Inserts a new song and returns the created entity (with the generated ID).</summary>
    Task<Song> CreateAsync(Song song);

    /// <summary>Updates an existing song. Returns false if the ID does not exist.</summary>
    Task<bool> UpdateAsync(int id, Song song);

    /// <summary>Deletes a song by its primary key. Returns false if the ID does not exist.</summary>
    Task<bool> DeleteAsync(int id);
}
