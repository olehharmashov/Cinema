using Domain.Movies;

namespace Api.Dtos;

public record MovieAttributesDto(
    string? Director = null,
    string? Country = null,
    string? Language = null,
    decimal? BudgetMillions = null)
{
    public static MovieAttributesDto FromDomainModel(MovieAttributes attributes)
        => new(attributes.Director, attributes.Country, attributes.Language, attributes.BudgetMillions);

    public MovieAttributes ToDomainModel()
        => new()
        {
            Director = Director,
            Country = Country,
            Language = Language,
            BudgetMillions = BudgetMillions
        };
}

public record MovieImageDto(Guid Id, Guid MovieId, string OriginalName, string FilePath)
{
    public static MovieImageDto FromDomainModel(MovieImage image)
        => new(image.Id.Value, image.MovieId.Value, image.OriginalName, image.GetFilePath());
}

public record MovieDto(
    Guid Id,
    string Title,
    string Description,
    int DurationMinutes,
    DateTime ReleaseDate,
    AgeRating AgeRating,
    MovieAttributesDto Attributes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<GenreDto> Genres)
{
    public static MovieDto FromDomainModel(Movie movie)
        => new(
            movie.Id.Value,
            movie.Title,
            movie.Description,
            movie.DurationMinutes,
            movie.ReleaseDate,
            movie.AgeRating,
            MovieAttributesDto.FromDomainModel(movie.Attributes),
            movie.CreatedAt,
            movie.UpdatedAt,
            movie.Genres?
                .Where(g => g.Genre is not null)
                .Select(g => GenreDto.FromDomainModel(g.Genre!))
                .ToList() ?? []);
}

public record CreateMovieDto(
    string Title,
    string Description,
    int DurationMinutes,
    DateTime ReleaseDate,
    AgeRating AgeRating,
    IReadOnlyList<Guid> GenreIds,
    MovieAttributesDto? Attributes = null);

public record UpdateMovieDto(
    Guid Id,
    string Title,
    string Description,
    int DurationMinutes,
    DateTime ReleaseDate,
    AgeRating AgeRating,
    IReadOnlyList<Guid> GenreIds,
    MovieAttributesDto? Attributes = null);

public record SearchMovieDto(
    string? Title = null,
    int? DurationMinutesFrom = null,
    int? DurationMinutesTo = null,
    DateTime? ReleaseDateFrom = null,
    DateTime? ReleaseDateTo = null,
    AgeRating? AgeRating = null,
    DateTime? CreatedAtFrom = null,
    DateTime? CreatedAtTo = null);
