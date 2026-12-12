using Application.Common.Interfaces.Repositories;
using Domain.Movies;
using LanguageExt;
using MediatR;

namespace Application.Movies.Commands;

public record DeleteMovieCommand : IRequest<bool>
{
    public required Guid MovieId { get; init; }
}

public class DeleteMovieCommandHandler(IMovieRepository movieRepository)
    : IRequestHandler<DeleteMovieCommand, bool>
{
    public async Task<bool> Handle(DeleteMovieCommand request, CancellationToken cancellationToken)
    {
        var movie = (await movieRepository.GetById(new MovieId(request.MovieId), cancellationToken))
            .MatchUnsafe(m => m, () => null);
        if (movie is null)
        {
            return false;
        }

        await movieRepository.Delete(movie, cancellationToken);
        return true;
    }
}
