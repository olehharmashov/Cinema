namespace Domain.Movies;

public class Movie
{
    public MovieId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public int DurationMinutes { get; private set; }
    public DateTime ReleaseDate { get; private set; }
    public AgeRating AgeRating { get; private set; }
    public MovieAttributes Attributes { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    public ICollection<MovieGenre>? Genres { get; private set; } = [];
    public ICollection<MovieImage>? Images { get; private set; } = [];

    private Movie(
        MovieId id,
        string title,
        string description,
        int durationMinutes,
        DateTime releaseDate,
        AgeRating ageRating,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        Title = title;
        Description = description;
        DurationMinutes = durationMinutes;
        ReleaseDate = releaseDate;
        AgeRating = ageRating;
        Attributes = MovieAttributes.Empty();
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Movie New(
        MovieId id,
        string title,
        string description,
        int durationMinutes,
        DateTime releaseDate,
        AgeRating ageRating,
        MovieAttributes? attributes = null)
    {
        var movie = new Movie(id, title, description, durationMinutes, releaseDate, ageRating, DateTime.UtcNow, null)
        {
            Attributes = attributes ?? MovieAttributes.Empty()
        };
        return movie;
    }

    public void UpdateDetails(
        string title,
        string description,
        int durationMinutes,
        DateTime releaseDate,
        AgeRating ageRating,
        MovieAttributes? attributes = null)
    {
        Title = title;
        Description = description;
        DurationMinutes = durationMinutes;
        ReleaseDate = releaseDate;
        AgeRating = ageRating;
        Attributes = attributes ?? MovieAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}
