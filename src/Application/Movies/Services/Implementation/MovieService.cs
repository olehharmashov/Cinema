using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Movies.Services.Abstract;
using Domain.Movies;

namespace Application.Movies.Services.Implementation;

public class MovieService(IMovieRepository movieRepository, IMovieQueries movieQueries) : IMovieService
{
    public async Task<IReadOnlyList<Movie>> GetMovies(CancellationToken cancellationToken)
        => await movieQueries.GetAll(cancellationToken);

    public async Task<Movie?> GetMovie(Guid id, CancellationToken cancellationToken)
        => await movieRepository.GetById(id, cancellationToken);

    public async Task<Movie> Add(string title, int durationMinutes, DateTime releaseDate, AgeRating ageRating, CancellationToken cancellationToken)
    {
        var existing = await movieRepository.GetByTitle(title, cancellationToken);
        if (existing is not null)
        {
            throw new ArgumentException($"Movie with title '{title}' already exists");
        }

        var movie = Movie.New(Guid.NewGuid(), title, durationMinutes, releaseDate, ageRating);
        return await movieRepository.Add(movie, cancellationToken);
    }

    public async Task<Movie?> Update(Guid id, string title, int durationMinutes, DateTime releaseDate, AgeRating ageRating, CancellationToken cancellationToken)
    {
        var movie = await movieRepository.GetById(id, cancellationToken);
        if (movie is null)
        {
            return null;
        }

        var sameTitle = await movieRepository.GetByTitle(title, cancellationToken);
        if (sameTitle is not null && sameTitle.Id != id)
        {
            throw new ArgumentException($"Movie with title '{title}' already exists");
        }

        movie.UpdateDetails(title, durationMinutes, releaseDate, ageRating);
        return await movieRepository.Update(movie, cancellationToken);
    }

    public async Task<bool> Delete(Guid id, CancellationToken cancellationToken)
    {
        var movie = await movieRepository.GetById(id, cancellationToken);
        if (movie is null)
        {
            return false;
        }

        await movieRepository.Delete(movie, cancellationToken);
        return true;
    }
}


