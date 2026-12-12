using Api.Dtos;
using Application.Movies.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("movies")]
[ApiController]
public class MoviesController(IMovieService movieService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovieDto>>> GetMovies(CancellationToken cancellationToken)
    {
        var movies = await movieService.GetMovies(cancellationToken);
        return movies.Select(MovieDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MovieDto>> GetMovie(Guid id, CancellationToken cancellationToken)
    {
        var movie = await movieService.GetMovie(id, cancellationToken);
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
        try
        {
            var movie = await movieService.Add(request.Title, request.DurationMinutes, request.ReleaseDate,
                request.AgeRating, cancellationToken);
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
        try
        {
            var movie = await movieService.Update(id, request.Title, request.DurationMinutes, request.ReleaseDate,
                request.AgeRating, cancellationToken);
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
        var deleted = await movieService.Delete(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
