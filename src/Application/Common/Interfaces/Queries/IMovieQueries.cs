using Domain.Movies;

namespace Application.Common.Interfaces.Queries;

public interface IMovieQueries
{
    Task<IReadOnlyList<Movie>> GetAll(CancellationToken cancellationToken);
    Task<Movie?> GetById(Guid id, CancellationToken cancellationToken);
}
