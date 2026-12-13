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
        dbMovie!.Title.Should().Be(_firstTestMovie.Title);
        dbMovie.DurationMinutes.Should().Be(_firstTestMovie.DurationMinutes);
        dbMovie.ReleaseDate.Should().Be(_firstTestMovie.ReleaseDate);
        dbMovie.AgeRating.Should().Be(_firstTestMovie.AgeRating);
    }

    [Fact]
    public async Task ShouldNotCreateMovieBecauseTitleAlreadyTaken()
    {
        // Arrange
        var request = new CreateMovieDto(
            Title: _secondTestMovie.Title,
            DurationMinutes: _secondTestMovie.DurationMinutes,
            ReleaseDate: _secondTestMovie.ReleaseDate,
            AgeRating: _secondTestMovie.AgeRating);

        // Act
        var response = await Client.PostAsJsonAsync(_createMovieRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbMovie = await Context.Movies.SingleAsync(x => x.Title == _secondTestMovie.Title);
        dbMovie.Id.Should().Be(_secondTestMovie.Id);
    }

    [Fact]
    public async Task ShouldNotCreateMovieBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateMovieDto(
            Title: "",
            DurationMinutes: -10,
            ReleaseDate: new DateTime(1500, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            AgeRating: AgeRating.PG13);

        // Act
        var response = await Client.PostAsJsonAsync(_createMovieRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var moviesCount = await Context.Movies.CountAsync();
        moviesCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldUpdateMovie()
    {
        // Arrange
        var request = new UpdateMovieDto(
            Title: _thirdTestMovie.Title,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating);

        // Act
        var response = await Client.PutAsJsonAsync(_updateMovieRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<MovieDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestMovie.Id.Value);

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(_thirdTestMovie.Title);
        dbMovie.DurationMinutes.Should().Be(_thirdTestMovie.DurationMinutes);
        dbMovie.ReleaseDate.Should().Be(_thirdTestMovie.ReleaseDate);
        dbMovie.AgeRating.Should().Be(_thirdTestMovie.AgeRating);
    }

    [Fact]
    public async Task ShouldUpdateMovieWithSameTitle()
    {
        // Arrange
        var request = new UpdateMovieDto(
            Title: _secondTestMovie.Title,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating);

        // Act
        var response = await Client.PutAsJsonAsync(_updateMovieRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<MovieDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestMovie.Id.Value);

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(_secondTestMovie.Title);
        dbMovie.DurationMinutes.Should().Be(_thirdTestMovie.DurationMinutes);
        dbMovie.ReleaseDate.Should().Be(_thirdTestMovie.ReleaseDate);
        dbMovie.AgeRating.Should().Be(_thirdTestMovie.AgeRating);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateMovieDto(
            Title: "",
            DurationMinutes: 0,
            ReleaseDate: new DateTime(1500, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            AgeRating: AgeRating.G);

        // Act
        var response = await Client.PutAsJsonAsync(_updateMovieRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(_secondTestMovie.Title);
        dbMovie.DurationMinutes.Should().Be(_secondTestMovie.DurationMinutes);
        dbMovie.ReleaseDate.Should().Be(_secondTestMovie.ReleaseDate);
        dbMovie.AgeRating.Should().Be(_secondTestMovie.AgeRating);
    }

    [Fact]
    public async Task ShouldGetAllMovies()
    {
        // Arrange
        await Context.Movies.AddAsync(_firstTestMovie);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync(_createMovieRoute);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Should().HaveCount(2);
        movies.Select(x => x.Id).Should().BeEquivalentTo([_firstTestMovie.Id.Value, _secondTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldGetMovieById()
    {
        // Act
        var response = await Client.GetAsync(_updateMovieRoute);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<MovieDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().NotBeNull();
        responseDto!.Id.Should().Be(dbMovie!.Id.Value);
        responseDto.Title.Should().Be(dbMovie.Title);
        responseDto.DurationMinutes.Should().Be(dbMovie.DurationMinutes);
        responseDto.ReleaseDate.Should().Be(dbMovie.ReleaseDate);
        responseDto.AgeRating.Should().Be(dbMovie.AgeRating);
    }

    [Fact]
    public async Task ShouldNotGetMovieBecauseMovieNotFound()
    {
        // Arrange
        var nonExistentRoute = $"movies/{MovieId.New()}";

        // Act
        var response = await Client.GetAsync(nonExistentRoute);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseTitleAlreadyTaken()
    {
        // Arrange
        await Context.Movies.AddAsync(_firstTestMovie);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = new UpdateMovieDto(
            Title: _firstTestMovie.Title,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating);

        // Act
        var response = await Client.PutAsJsonAsync(_updateMovieRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var firstDbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        firstDbMovie.Should().NotBeNull();
        firstDbMovie!.Title.Should().Be(_firstTestMovie.Title);
        firstDbMovie.DurationMinutes.Should().Be(_firstTestMovie.DurationMinutes);

        var secondDbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        secondDbMovie.Should().NotBeNull();
        secondDbMovie!.Title.Should().Be(_secondTestMovie.Title);
        secondDbMovie.DurationMinutes.Should().Be(_secondTestMovie.DurationMinutes);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseMovieNotFound()
    {
        // Arrange
        var nonExistentRoute = $"movies/{MovieId.New()}";
        var request = new UpdateMovieDto(
            Title: _thirdTestMovie.Title,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating);

        // Act
        var response = await Client.PutAsJsonAsync(nonExistentRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteMovie()
    {
        // Act
        var response = await Client.DeleteAsync(_updateMovieRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteMovieBecauseMovieNotFound()
    {
        // Arrange
        var nonExistentRoute = $"movies/{MovieId.New()}";

        // Act
        var response = await Client.DeleteAsync(nonExistentRoute);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().NotBeNull();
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
