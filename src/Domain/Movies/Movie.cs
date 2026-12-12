namespace Domain.Movies;

public class Movie
{
    public MovieId Id { get; }
    public string Title { get; private set; }
    public int DurationMinutes { get; private set; }
    public DateTime ReleaseDate { get; private set; }
    public AgeRating AgeRating { get; private set; }
    public DateTime CreatedAt { get; }

    private Movie(MovieId id, string title, int durationMinutes, DateTime releaseDate, AgeRating ageRating, DateTime createdAt)
        => (Id, Title, DurationMinutes, ReleaseDate, AgeRating, CreatedAt) = (id, title, durationMinutes, releaseDate, ageRating, createdAt);

    public static Movie New(MovieId id, string title, int durationMinutes, DateTime releaseDate, AgeRating ageRating)
        => new(id, title, durationMinutes, releaseDate, ageRating, DateTime.UtcNow);

    public void UpdateDetails(string title, int durationMinutes, DateTime releaseDate, AgeRating ageRating)
        => (Title, DurationMinutes, ReleaseDate, AgeRating) = (title, durationMinutes, releaseDate, ageRating);
}

