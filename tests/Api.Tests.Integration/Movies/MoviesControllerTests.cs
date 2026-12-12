using System.Net.Http.Json;
using Api.Dtos;
using Domain.Movies;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Xunit;

namespace Api.Tests.Integration.Movies;

public class MoviesControllerTests : BaseIntegrationTest
{
    public MoviesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldCreateMovie()
    {
        // Arrange
        var request = new CreateMovieDto(
            "Test movie",
            120,
            new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            AgeRating.PG13);

        // Act
        var response = await Client.PostAsJsonAsync("movies", request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<MovieDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == new MovieId(responseDto!.Id));
        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(request.Title);
        dbMovie.DurationMinutes.Should().Be(request.DurationMinutes);
        dbMovie.ReleaseDate.Should().Be(request.ReleaseDate);
        dbMovie.AgeRating.Should().Be(request.AgeRating);
    }
}

