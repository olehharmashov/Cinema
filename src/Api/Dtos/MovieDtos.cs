using System.ComponentModel.DataAnnotations;
using Domain.Movies;

namespace Api.Dtos;

public record MovieDto(Guid Id, string Title, int DurationMinutes, DateTime ReleaseDate, AgeRating AgeRating, DateTime CreatedAt)
{
    public static MovieDto FromDomainModel(Movie movie)
        => new(movie.Id, movie.Title, movie.DurationMinutes, movie.ReleaseDate, movie.AgeRating, movie.CreatedAt);
}

public record CreateMovieDto(
    [Required, MaxLength(255)] string Title,
    [Range(1, 1000)] int DurationMinutes,
    DateTime ReleaseDate,
    [EnumDataType(typeof(AgeRating))] AgeRating AgeRating);

public record UpdateMovieDto(
    [Required, MaxLength(255)] string Title,
    [Range(1, 1000)] int DurationMinutes,
    DateTime ReleaseDate,
    [EnumDataType(typeof(AgeRating))] AgeRating AgeRating);
