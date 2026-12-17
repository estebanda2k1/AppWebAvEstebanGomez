using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Data;

/// <summary>
/// Entity Framework Core DbContext that maps the Song entity to the existing
/// TBL_SONG table in the BDD_PoliMusic_Song database.
/// The database schema is managed externally; this context only reads/writes data.
/// </summary>
public class SongDbContext : DbContext
{
    public SongDbContext(DbContextOptions<SongDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet mapped to the TBL_SONG table.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Fluent API configuration for the TBL_SONG table mapping.
    /// Mirrors the existing SQL Server schema without modifying it.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            // Map to the existing table name
            entity.ToTable("TBL_SONG");

            // Primary key: ID_SONG (IDENTITY)
            entity.HasKey(e => e.IdSong)
                  .HasName("PK_TBL_SONG");

            entity.Property(e => e.IdSong)
                  .HasColumnName("ID_SONG")
                  .HasColumnType("int")
                  .ValueGeneratedOnAdd();

            // SONG_NAME: varchar(50) NOT NULL
            entity.Property(e => e.SongName)
                  .HasColumnName("SONG_NAME")
                  .HasColumnType("varchar(50)")
                  .HasMaxLength(50)
                  .IsRequired();

            // SONG_PATH: varchar(255) NOT NULL
            entity.Property(e => e.SongPath)
                  .HasColumnName("SONG_PATH")
                  .HasColumnType("varchar(255)")
                  .HasMaxLength(255)
                  .IsRequired();

            // PLAYS: int NULL
            entity.Property(e => e.Plays)
                  .HasColumnName("PLAYS")
                  .HasColumnType("int")
                  .IsRequired(false);
        });
    }
}
