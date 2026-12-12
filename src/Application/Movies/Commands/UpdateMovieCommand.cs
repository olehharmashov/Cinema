using Application.Common.Interfaces.Repositories;
using Domain.Movies;
using LanguageExt;
using MediatR;

namespace Application.Movies.Commands;

public record UpdateMovieCommand : IRequest<Movie?>
{
    public required Guid MovieId { get; init; }
    public required string Title { get; init; }
    public required int DurationMinutes { get; init; }
    public required DateTime ReleaseDate { get; init; }
    public required AgeRating AgeRating { get; init; }
}

public class UpdateMovieCommandHandler(IMovieRepository movieRepository)
    : IRequestHandler<UpdateMovieCommand, Movie?>
{
    public async Task<Movie?> Handle(UpdateMovieCommand request, CancellationToken cancellationToken)
    {
        var movie = (await movieRepository.GetById(new MovieId(request.MovieId), cancellationToken))
            .MatchUnsafe(m => m, () => null);
        if (movie is null)
        {
            return null;
        }

        var sameTitle = await movieRepository.GetByTitle(request.Title, cancellationToken);
        var isDuplicate = sameTitle.Match(m => m.Id != movie.Id, () => false);
        if (isDuplicate)
        {
            throw new ArgumentException($"Movie with title '{request.Title}' already exists");
        }

        movie.UpdateDetails(request.Title, request.DurationMinutes, request.ReleaseDate, request.AgeRating);
        return await movieRepository.Update(movie, cancellationToken);
    }
}
