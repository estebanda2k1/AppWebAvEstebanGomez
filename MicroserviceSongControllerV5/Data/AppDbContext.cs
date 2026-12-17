using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// Entity Framework Core DbContext that represents the session with the SQL Server database.
/// It exposes a DbSet for each table the API works with.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// The connection string and provider are injected through DbContextOptions by Program.cs.
    /// </summary>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Represents the [TBL_SONG] table.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Fluent API mapping between the Song entity and the existing SQL Server table.
    /// Using explicit column names avoids EF Core's default PascalCase naming (IdSong -> IdSong column).
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            // Map the entity to the existing table name.
            entity.ToTable("TBL_SONG");

            // Map the primary key (SQL Server generates the value via IDENTITY(1,1)).
            entity.HasKey(e => e.IdSong).HasName("PK_TBL_SONG");
            entity.Property(e => e.IdSong)
                  .HasColumnName("ID_SONG")
                  .ValueGeneratedOnAdd();

            // NOT NULL varchar(50)
            entity.Property(e => e.SongName)
                  .HasColumnName("SONG_NAME")
                  .HasMaxLength(50)
                  .IsRequired();

            // NOT NULL varchar(255)
            entity.Property(e => e.SongPath)
                  .HasColumnName("SONG_PATH")
                  .HasMaxLength(255)
                  .IsRequired();

            // NULL int
            entity.Property(e => e.Plays)
                  .HasColumnName("PLAYS")
                  .IsRequired(false);
        });
    }
}
