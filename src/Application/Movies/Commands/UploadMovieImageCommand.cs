using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Movies.Exceptions;
using Domain.Movies;
using LanguageExt;
using MediatR;

namespace Application.Movies.Commands;

public record UploadMovieImageCommand : IRequest<Either<MovieException, MovieImage>>
{
    public required Guid MovieId { get; init; }
    public required string OriginalName { get; init; }
    public required Stream FileStream { get; init; }
}

public class UploadMovieImageCommandHandler(
    IMovieRepository movieRepository,
    IMovieImageRepository movieImageRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadMovieImageCommand, Either<MovieException, MovieImage>>
{
    public async Task<Either<MovieException, MovieImage>> Handle(
        UploadMovieImageCommand request,
        CancellationToken cancellationToken)
    {
        var movieId = new MovieId(request.MovieId);
        var movie = await movieRepository.GetById(movieId, cancellationToken);

        return await movie.MatchAsync(
            m => UploadImage(m, request, cancellationToken),
            () => new MovieNotFoundException(movieId));
    }

    private async Task<Either<MovieException, MovieImage>> UploadImage(
        Movie movie,
        UploadMovieImageCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var image = MovieImage.New(movie.Id, request.OriginalName);
            await movieImageRepository.Add(image, cancellationToken);
            await fileStorage.UploadAsync(request.FileStream, image.GetFilePath(), cancellationToken);

            return image;
        }
        catch (Exception exception)
        {
            return new MovieUnhandledException(movie.Id, exception);
        }
    }
}
