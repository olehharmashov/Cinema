using Application.Common.Interfaces;
using Domain.Movies;

namespace Infrastructure.Persistence.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly List<Movie> _movies = [];
    private readonly object _lock = new();

    public Task<IReadOnlyList<Movie>> GetAll(CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<Movie>>(_movies.ToList());
        }
    }

    public Task<Movie?> GetById(Guid id, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            return Task.FromResult(_movies.FirstOrDefault(x => x.Id == id));
        }
    }

    public Task<Movie?> GetByTitle(string title, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            return Task.FromResult(_movies.FirstOrDefault(x =>
                string.Equals(x.Title, title, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public Task<Movie> Add(Movie movie, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            _movies.Add(movie);
            return Task.FromResult(movie);
        }
    }

    public Task<Movie> Update(Movie movie, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            var index = _movies.FindIndex(x => x.Id == movie.Id);
            if (index >= 0)
            {
                _movies[index] = movie;
            }
            return Task.FromResult(movie);
        }
    }

    public Task Delete(Movie movie, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            _movies.RemoveAll(x => x.Id == movie.Id);
            return Task.CompletedTask;
        }
    }
}
