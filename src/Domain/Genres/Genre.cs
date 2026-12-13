using Domain.Movies;

namespace Domain.Genres;

public class Genre
{
    public GenreId Id { get; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; }

    public ICollection<MovieGenre>? Movies { get; private set; } = [];

    private Genre(GenreId id, string name, DateTime createdAt)
        => (Id, Name, CreatedAt) = (id, name, createdAt);

    public static Genre New(GenreId id, string name)
        => new(id, name, DateTime.UtcNow);
}
