using Domain.Movies;

namespace Application.Common.Interfaces.Repositories;

public interface IMovieGenreRepository
{
    Task<IReadOnlyList<MovieGenre>> GetByMovieId(MovieId movieId, CancellationToken cancellationToken);
    Task AddRange(IReadOnlyList<MovieGenre> movieGenres, CancellationToken cancellationToken);
    Task RemoveRange(IReadOnlyList<MovieGenre> movieGenres, CancellationToken cancellationToken);
}
