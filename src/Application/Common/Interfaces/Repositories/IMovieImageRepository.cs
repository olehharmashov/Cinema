using Domain.Movies;

namespace Application.Common.Interfaces.Repositories;

public interface IMovieImageRepository
{
    Task<MovieImage> Add(MovieImage movieImage, CancellationToken cancellationToken);
}
