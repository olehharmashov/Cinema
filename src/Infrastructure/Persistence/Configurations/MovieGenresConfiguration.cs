using Domain.Genres;
using Domain.Movies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MovieGenresConfiguration : IEntityTypeConfiguration<MovieGenre>
{
    public void Configure(EntityTypeBuilder<MovieGenre> builder)
    {
        builder.HasKey(x => new { x.MovieId, x.GenreId });

        builder.Property(x => x.MovieId).HasConversion(x => x.Value, x => new MovieId(x));
        builder.Property(x => x.GenreId).HasConversion(x => x.Value, x => new GenreId(x));

        builder.HasOne(x => x.Movie)
            .WithMany(x => x.Genres)
            .HasForeignKey(x => x.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Genre)
            .WithMany(x => x.Movies)
            .HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
