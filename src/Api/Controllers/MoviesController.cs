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
        if (id == Guid.Empty)
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["id"] = ["Movie id cannot be empty."]
            }));
        }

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
            Description = request.Description,
            DurationMinutes = request.DurationMinutes,
            ReleaseDate = request.ReleaseDate,
            AgeRating = request.AgeRating,
            GenreIds = request.GenreIds,
            Attributes = request.Attributes?.ToDomainModel()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<MovieDto>>(
            m => CreatedAtAction(nameof(GetMovie), new { id = m.Id.Value }, MovieDto.FromDomainModel(m)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<MovieDto>> UpdateMovie(
        [FromBody] UpdateMovieDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateMovieCommand
        {
            MovieId = request.Id,
            Title = request.Title,
            Description = request.Description,
            DurationMinutes = request.DurationMinutes,
            ReleaseDate = request.ReleaseDate,
            AgeRating = request.AgeRating,
            GenreIds = request.GenreIds,
            Attributes = request.Attributes?.ToDomainModel()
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

    [HttpPost("{id:guid}/images")]
    public async Task<ActionResult<MovieImageDto>> UploadMovieImage(
        Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["file"] = ["File is required and cannot be empty."]
            }));
        }

        await using var stream = file.OpenReadStream();
        var input = new UploadMovieImageCommand
        {
            MovieId = id,
            OriginalName = file.FileName,
            FileStream = stream
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<MovieImageDto>>(
            image => Created($"/movies/{id}/images/{image.Id.Value}", MovieImageDto.FromDomainModel(image)),
            e => e.ToObjectResult());
    }
}
