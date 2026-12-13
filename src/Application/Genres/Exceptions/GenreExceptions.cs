using Domain.Genres;

namespace Application.Genres.Exceptions;

public abstract class GenreException(GenreId genreId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public GenreId GenreId { get; } = genreId;
}

public class GenreAlreadyExistsException(GenreId genreId)
    : GenreException(genreId, $"Genre already exists under id {genreId}");

public class GenreNotFoundException(GenreId genreId)
    : GenreException(genreId, $"Genre not found under id {genreId}");

public class GenreUnhandledException(GenreId genreId, Exception? innerException = null)
    : GenreException(genreId, $"Unhandled exception under id {genreId}", innerException);
