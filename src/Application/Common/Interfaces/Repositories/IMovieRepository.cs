using Domain.Movies;

namespace Application.Common.Interfaces.Repositories;

public interface IMovieRepository
{
    Task<Movie?> GetById(Guid id, CancellationToken cancellationToken);
    Task<Movie?> GetByTitle(string title, CancellationToken cancellationToken);
    Task<Movie> Add(Movie movie, CancellationToken cancellationToken);
    Task<Movie> Update(Movie movie, CancellationToken cancellationToken);
    Task Delete(Movie movie, CancellationToken cancellationToken);
}
