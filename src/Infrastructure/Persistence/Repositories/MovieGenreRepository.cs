using Application.Common.Interfaces.Repositories;
using Domain.Movies;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class MovieGenreRepository(ApplicationDbContext context) : IMovieGenreRepository
{
    public async Task<IReadOnlyList<MovieGenre>> GetByMovieId(MovieId movieId, CancellationToken cancellationToken)
    {
        return await context.MovieGenres
            .Where(x => x.MovieId == movieId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRange(IReadOnlyList<MovieGenre> movieGenres, CancellationToken cancellationToken)
    {
        await context.MovieGenres.AddRangeAsync(movieGenres, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveRange(IReadOnlyList<MovieGenre> movieGenres, CancellationToken cancellationToken)
    {
        context.MovieGenres.RemoveRange(movieGenres);
        await context.SaveChangesAsync(cancellationToken);
    }
}
