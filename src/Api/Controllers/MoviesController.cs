using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Movies.Commands;
using Domain.Movies;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("movies")]
[ApiController]
public class MoviesController(
    ISender sender,
    IMovieQueries movieQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovieDto>>> GetMovies(CancellationToken cancellationToken)
    {
        var movies = await movieQueries.GetAll(cancellationToken);
        return movies.Select(MovieDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MovieDto>> GetMovie(Guid id, CancellationToken cancellationToken)
    {
        var movie = await movieQueries.GetById(new MovieId(id), cancellationToken);

        return movie.Match<ActionResult<MovieDto>>(
            m => MovieDto.FromDomainModel(m),
            () => NotFound());
    }

    [HttpPost("filter")]
    public async Task<ActionResult<IReadOnlyList<MovieDto>>> FilterMovies(
        [FromBody] SearchMovieDto request,
        CancellationToken cancellationToken)
    {
        var movies = await movieQueries.Filter(
            request.Title,
            request.DurationMinutesFrom,
            request.DurationMinutesTo,
            request.ReleaseDateFrom,
            request.ReleaseDateTo,
            request.AgeRating,
            request.CreatedAtFrom,
            request.CreatedAtTo,
            cancellationToken);

        return movies.Select(MovieDto.FromDomainModel).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<MovieDto>> CreateMovie(
        [FromBody] CreateMovieDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateMovieCommand
        {
            Title = request.Title,
            DurationMinutes = request.DurationMinutes,
            ReleaseDate = request.ReleaseDate,
            AgeRating = request.AgeRating
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<MovieDto>>(
            m => CreatedAtAction(nameof(GetMovie), new { id = m.Id.Value }, MovieDto.FromDomainModel(m)),
            e => e.ToObjectResult());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MovieDto>> UpdateMovie(
        Guid id,
        [FromBody] UpdateMovieDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateMovieCommand
        {
            MovieId = id,
            Title = request.Title,
            DurationMinutes = request.DurationMinutes,
            ReleaseDate = request.ReleaseDate,
            AgeRating = request.AgeRating
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<MovieDto>>(
            m => MovieDto.FromDomainModel(m),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteMovie(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteMovieCommand { MovieId = id }, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}
