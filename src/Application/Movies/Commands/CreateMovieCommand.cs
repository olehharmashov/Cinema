using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Movies.Exceptions;
using Domain.Genres;
using Domain.Movies;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Movies.Commands;

public record CreateMovieCommand : IRequest<Either<MovieException, Movie>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required int DurationMinutes { get; init; }
    public required DateTime ReleaseDate { get; init; }
    public required AgeRating AgeRating { get; init; }
    public required IReadOnlyList<Guid> GenreIds { get; init; }
    public MovieAttributes? Attributes { get; init; }
}

public class CreateMovieCommandHandler(
    IMovieRepository movieRepository,
    IGenreRepository genreRepository,
    IMovieGenreRepository movieGenreRepository,
    INotificationService notificationService)
    : IRequestHandler<CreateMovieCommand, Either<MovieException, Movie>>
{
    public async Task<Either<MovieException, Movie>> Handle(
        CreateMovieCommand request,
        CancellationToken cancellationToken)
    {
        var existingMovie = await movieRepository.GetByTitle(request.Title, cancellationToken);

        return await existingMovie.MatchAsync(
            m => new MovieAlreadyExistsException(m.Id),
            () => CheckGenresExist(request.GenreIds, cancellationToken)
                .BindAsync(genreIds => CreateEntity(request, genreIds, cancellationToken)));
    }

    private async Task<Either<MovieException, IReadOnlyList<GenreId>>> CheckGenresExist(
        IReadOnlyList<Guid> rawGenreIds,
        CancellationToken cancellationToken)
    {
        var requestedIds = rawGenreIds.Distinct().Select(id => new GenreId(id)).ToList();
        var existingGenres = await genreRepository.GetByIds(requestedIds, cancellationToken);
        var existingIds = existingGenres.Select(g => g.Id).ToHashSet();
        var missingIds = requestedIds.Where(id => !existingIds.Contains(id)).ToList();

        return missingIds.Count > 0
            ? new MovieGenresNotFoundException(MovieId.Empty(), missingIds)
            : requestedIds;
    }

    private async Task<Either<MovieException, Movie>> CreateEntity(
        CreateMovieCommand request,
        IReadOnlyList<GenreId> genreIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var movie = Movie.New(
                MovieId.New(),
                request.Title,
                request.Description,
                request.DurationMinutes,
                request.ReleaseDate,
                request.AgeRating,
                request.Attributes);

            await movieRepository.Add(movie, cancellationToken);

            var movieGenres = genreIds.Select(gid => MovieGenre.New(movie.Id, gid)).ToList();
            await movieGenreRepository.AddRange(movieGenres, cancellationToken);

            var createdMovieOption = await movieRepository.GetById(movie.Id, cancellationToken);
            var createdMovie = createdMovieOption.Match(m => m, () => movie);

            await notificationService.SendMovieCreatedNotificationAsync(createdMovie, cancellationToken);

            return createdMovie;
        }
        catch (Exception exception)
        {
            return new MovieUnhandledException(MovieId.Empty(), exception);
        }
    }
}
