using Domain.Movies;

namespace Application.Common.Interfaces.Services;

public interface INotificationService
{
    Task SendMovieCreatedNotificationAsync(Movie movie, CancellationToken cancellationToken);
}
