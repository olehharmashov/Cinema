using Domain.Movies;

namespace Application.Common.Interfaces;

public interface IMovieRepository
{
    Task<IReadOnlyList<Movie>> GetAll(CancellationToken cancellationToken);
    Task<Movie?> GetById(Guid id, CancellationToken cancellationToken);
    Task<Movie?> GetByTitle(string title, CancellationToken cancellationToken);
    Task<Movie> Add(Movie movie, CancellationToken cancellationToken);
    Task<Movie> Update(Movie movie, CancellationToken cancellationToken);
    Task Delete(Movie movie, CancellationToken cancellationToken);
}
