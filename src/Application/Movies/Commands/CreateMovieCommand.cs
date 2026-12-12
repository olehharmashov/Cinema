using Application.Common.Interfaces.Repositories;
using Domain.Movies;
using MediatR;

namespace Application.Movies.Commands;

public record CreateMovieCommand : IRequest<Movie>
{
    public required string Title { get; init; }
    public required int DurationMinutes { get; init; }
    public required DateTime ReleaseDate { get; init; }
    public required AgeRating AgeRating { get; init; }
}

public class CreateMovieCommandHandler(IMovieRepository movieRepository)
    : IRequestHandler<CreateMovieCommand, Movie>
{
    public async Task<Movie> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
    {
        var existingMovie = await movieRepository.GetByTitle(request.Title, cancellationToken);
        if (existingMovie is not null)
        {
            throw new ArgumentException($"Movie with title '{request.Title}' already exists");
        }

        var movie = Movie.New(Guid.NewGuid(), request.Title, request.DurationMinutes, request.ReleaseDate,
            request.AgeRating);
        return await movieRepository.Add(movie, cancellationToken);
    }
}
