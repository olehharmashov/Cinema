using Domain.Genres;

namespace Domain.Movies;

public class MovieGenre
{
    public MovieId MovieId { get; }
    public Movie? Movie { get; private set; }

    public GenreId GenreId { get; }
    public Genre? Genre { get; private set; }

    private MovieGenre(MovieId movieId, GenreId genreId)
        => (MovieId, GenreId) = (movieId, genreId);

    public static MovieGenre New(MovieId movieId, GenreId genreId)
        => new(movieId, genreId);
}
