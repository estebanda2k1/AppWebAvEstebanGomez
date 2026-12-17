using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Repositories;

/// <summary>
/// Abstraction for song persistence operations (Dependency Inversion Principle).
/// </summary>
public interface ISongRepository
{
    /// <summary>
    /// Retrieves all songs.
    /// </summary>
    Task<IEnumerable<Song>> GetAllAsync();

    /// <summary>
    /// Retrieves a song by its ID, or null if it does not exist.
    /// </summary>
    Task<Song?> GetByIdAsync(int id);

    /// <summary>
    /// Inserts a new song and returns the created entity (with generated ID).
    /// </summary>
    Task<Song> CreateAsync(Song song);

    /// <summary>
    /// Updates an existing song. Returns the updated entity, or null if it does not exist.
    /// </summary>
    Task<Song?> UpdateAsync(int id, Song song);

    /// <summary>
    /// Deletes a song by its ID. Returns true if deleted, false if it does not exist.
    /// </summary>
    Task<bool> DeleteAsync(int id);
}
