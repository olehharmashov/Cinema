using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Genres.Commands;
using Domain.Genres;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("genres")]
[ApiController]
public class GenresController(
    ISender sender,
    IGenreQueries genreQueries) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GenreDto>> GetGenre(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["id"] = ["Genre id cannot be empty."]
            }));
        }

        var genre = await genreQueries.GetById(new GenreId(id), cancellationToken);

        return genre.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<GenreDto>> CreateGenre(
        [FromBody] CreateGenreDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateGenreCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            g => CreatedAtAction(nameof(GetGenre), new { id = g.Id.Value }, GenreDto.FromDomainModel(g)),
            e => e.ToObjectResult());
    }
}
