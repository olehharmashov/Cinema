namespace Domain.Movies;

public class MovieImage
{
    public MovieImageId Id { get; }
    public string OriginalName { get; private set; }
    public MovieId MovieId { get; }
    public Movie? Movie { get; private set; }

    private MovieImage(MovieImageId id, MovieId movieId, string originalName)
        => (Id, MovieId, OriginalName) = (id, movieId, originalName);

    public static MovieImage New(MovieId movieId, string originalName)
        => new(MovieImageId.New(), movieId, originalName);

    public string GetFilePath()
        => $"{MovieId}/{Id}{Path.GetExtension(OriginalName)}";
}
