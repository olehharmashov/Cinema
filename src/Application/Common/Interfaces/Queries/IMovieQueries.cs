using Domain.Movies;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IMovieQueries
{
    Task<IReadOnlyList<Movie>> GetAll(CancellationToken cancellationToken);
    Task<Option<Movie>> GetById(MovieId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Movie>> Filter(
        string? title,
        int? durationMinutesFrom,
        int? durationMinutesTo,
        DateTime? releaseDateFrom,
        DateTime? releaseDateTo,
        AgeRating? ageRating,
        DateTime? createdAtFrom,
        DateTime? createdAtTo,
        CancellationToken cancellationToken);
}
