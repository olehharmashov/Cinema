using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;
using Domain.Movies;

namespace Tests.Common;

public class InMemoryNotificationService : INotificationService
{
    public ConcurrentBag<Movie> SentMovies { get; } = [];

    public Task SendMovieCreatedNotificationAsync(Movie movie, CancellationToken cancellationToken)
    {
        SentMovies.Add(movie);
        return Task.CompletedTask;
    }
}
