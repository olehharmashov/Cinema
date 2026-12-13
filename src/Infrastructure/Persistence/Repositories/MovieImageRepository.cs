using Application.Common.Interfaces.Repositories;
using Domain.Movies;

namespace Infrastructure.Persistence.Repositories;

public class MovieImageRepository(ApplicationDbContext context) : IMovieImageRepository
{
    public async Task<MovieImage> Add(MovieImage movieImage, CancellationToken cancellationToken)
    {
        await context.MovieImages.AddAsync(movieImage, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return movieImage;
    }
}
