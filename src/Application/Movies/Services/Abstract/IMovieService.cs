using Domain.Movies;

namespace Application.Movies.Services.Abstract;

public interface IMovieService
{
    Task<IReadOnlyList<Movie>> GetMovies(CancellationToken cancellationToken);
    Task<Movie?> GetMovie(Guid id, CancellationToken cancellationToken);
    Task<Movie> Add(string title, int durationMinutes, DateTime releaseDate, AgeRating ageRating, CancellationToken cancellationToken);
    Task<Movie?> Update(Guid id, string title, int durationMinutes, DateTime releaseDate, AgeRating ageRating, CancellationToken cancellationToken);
    Task<bool> Delete(Guid id, CancellationToken cancellationToken);
}
