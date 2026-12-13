using Application.Common.Interfaces.Services;
using Domain.Movies;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class NotificationService(ILogger<NotificationService> logger) : INotificationService
{
    public Task SendMovieCreatedNotificationAsync(Movie movie, CancellationToken cancellationToken)
    {
        logger.LogInformation("Notification sent for newly created movie {MovieId} ({Title})", movie.Id, movie.Title);
        return Task.CompletedTask;
    }
}
