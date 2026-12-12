using Api.Dtos;
using Application.Common.Interfaces.Queries;
using Application.Movies.Commands;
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
        var movie = await movieQueries.GetById(id, cancellationToken);
        if (movie is null)
        {
            return NotFound();
        }

        return MovieDto.FromDomainModel(movie);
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

        try
        {
            var movie = await sender.Send(input, cancellationToken);
            var dto = MovieDto.FromDomainModel(movie);
            return CreatedAtAction(nameof(GetMovie), new { id = dto.Id }, dto);
        }
        catch (ArgumentException exception)
        {
            return Conflict(exception.Message);
        }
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

        try
        {
            var movie = await sender.Send(input, cancellationToken);
            if (movie is null)
            {
                return NotFound();
            }

            return MovieDto.FromDomainModel(movie);
        }
        catch (ArgumentException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteMovie(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await sender.Send(new DeleteMovieCommand { MovieId = id }, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
