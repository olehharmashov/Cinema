using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Movies;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Movies;
using Xunit;

namespace Api.Tests.Integration.Movies;

public class MoviesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Movie _firstTestMovie;
    private readonly Movie _secondTestMovie;
    private readonly Movie _thirdTestMovie;

    private readonly string _createMovieRoute;
    private readonly string _updateMovieRoute;

    public MoviesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestMovie = MoviesTestData.FirstTestMovie();
        _secondTestMovie = MoviesTestData.SecondTestMovie();
        _thirdTestMovie = MoviesTestData.ThirdTestMovie();

        _createMovieRoute = "movies";
        _updateMovieRoute = $"movies/{_secondTestMovie.Id}";
    }

    [Fact]
    public async Task ShouldCreateMovie()
    {
        // Arrange
        var request = new CreateMovieDto(
            _firstTestMovie.Title,
            _firstTestMovie.DurationMinutes,
            _firstTestMovie.ReleaseDate,
            _firstTestMovie.AgeRating);

        // Act
        var response = await Client.PostAsJsonAsync(_createMovieRoute, request, TestExtensions.JsonOptions);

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

    public async Task InitializeAsync()
    {
        await Context.Movies.AddAsync(_secondTestMovie);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Movies.RemoveRange(Context.Movies);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}
