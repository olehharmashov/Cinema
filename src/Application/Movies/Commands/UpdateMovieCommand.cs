using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Movies.Exceptions;
using Domain.Genres;
using Domain.Movies;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Movies.Commands;

public record UpdateMovieCommand : IRequest<Either<MovieException, Movie>>
{
    public required Guid MovieId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required int DurationMinutes { get; init; }
    public required DateTime ReleaseDate { get; init; }
    public required AgeRating AgeRating { get; init; }
    public required IReadOnlyList<Guid> GenreIds { get; init; }
    public MovieAttributes? Attributes { get; init; }
}

public class UpdateMovieCommandHandler(
    IApplicationDbContext dbContext,
    IMovieRepository movieRepository,
    IGenreRepository genreRepository,
    IMovieGenreRepository movieGenreRepository)
    : IRequestHandler<UpdateMovieCommand, Either<MovieException, Movie>>
{
    public async Task<Either<MovieException, Movie>> Handle(
        UpdateMovieCommand request,
        CancellationToken cancellationToken)
    {
        var movieId = new MovieId(request.MovieId);

        using var transaction = await dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            var movie = await movieRepository.GetById(movieId, cancellationToken);

            var result = await movie.MatchAsync(
                m => CheckDuplicates(m.Id, request.Title, cancellationToken)
                    .BindAsync(_ => CheckGenresExist(m.Id, request.GenreIds, cancellationToken))
                    .BindAsync(genreIds => UpdateEntityAndGenres(m, request, genreIds, cancellationToken)),
                () => new MovieNotFoundException(movieId));

            result.Match(
                _ => transaction.Commit(),
                _ => transaction.Rollback());

            return result;
        }
        catch (Exception exception)
        {
            transaction.Rollback();
            return new MovieUnhandledException(movieId, exception);
        }
    }

    private async Task<Either<MovieException, Unit>> CheckDuplicates(
        MovieId currentMovieId,
        string title,
        CancellationToken cancellationToken)
    {
        var movie = await movieRepository.GetByTitle(title, cancellationToken);

        return movie.Match<Either<MovieException, Unit>>(
            m => m.Id == currentMovieId ? Unit.Default : new MovieAlreadyExistsException(m.Id),
            () => Unit.Default);
    }

    private async Task<Either<MovieException, IReadOnlyList<GenreId>>> CheckGenresExist(
        MovieId movieId,
        IReadOnlyList<Guid> rawGenreIds,
        CancellationToken cancellationToken)
    {
        var requestedIds = rawGenreIds.Distinct().Select(id => new GenreId(id)).ToList();
        var existingGenres = await genreRepository.GetByIds(requestedIds, cancellationToken);
        var existingIds = existingGenres.Select(g => g.Id).ToHashSet();
        var missingIds = requestedIds.Where(id => !existingIds.Contains(id)).ToList();

        return missingIds.Count > 0
            ? new MovieGenresNotFoundException(movieId, missingIds)
            : requestedIds;
    }

    private async Task<Either<MovieException, Movie>> UpdateEntityAndGenres(
        Movie movie,
        UpdateMovieCommand request,
        IReadOnlyList<GenreId> requestedGenreIds,
        CancellationToken cancellationToken)
    {
        try
        {
            movie.UpdateDetails(
                request.Title,
                request.Description,
                request.DurationMinutes,
                request.ReleaseDate,
                request.AgeRating,
                request.Attributes);

            await movieRepository.Update(movie, cancellationToken);

            var currentLinks = await movieGenreRepository.GetByMovieId(movie.Id, cancellationToken);
            var currentIds = currentLinks.Select(x => x.GenreId).ToHashSet();
            var requestedSet = requestedGenreIds.ToHashSet();

            var toRemove = currentLinks.Where(x => !requestedSet.Contains(x.GenreId)).ToList();
            if (toRemove.Count > 0)
            {
                await movieGenreRepository.RemoveRange(toRemove, cancellationToken);
            }

            var toAdd = requestedGenreIds
                .Where(gid => !currentIds.Contains(gid))
                .Select(gid => MovieGenre.New(movie.Id, gid))
                .ToList();
            if (toAdd.Count > 0)
            {
                await movieGenreRepository.AddRange(toAdd, cancellationToken);
            }

            var updatedMovieOption = await movieRepository.GetById(movie.Id, cancellationToken);
            return updatedMovieOption.Match(m => m, () => movie);
        }
        catch (Exception exception)
        {
            return new MovieUnhandledException(movie.Id, exception);
        }
    }
}
