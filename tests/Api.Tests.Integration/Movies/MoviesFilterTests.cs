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

public class MoviesFilterTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Movie _firstTestMovie;
    private readonly Movie _secondTestMovie;
    private readonly Movie _thirdTestMovie;
    private readonly Movie _fourthTestMovie;

    private readonly string _filterRoute;

    private DateTime _secondCreatedAt;
    private DateTime _thirdCreatedAt;

    public MoviesFilterTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestMovie = MoviesTestData.FirstTestMovie();
        Thread.Sleep(25);
        _secondTestMovie = MoviesTestData.SecondTestMovie();
        Thread.Sleep(25);
        _thirdTestMovie = MoviesTestData.ThirdTestMovie();
        Thread.Sleep(25);
        _fourthTestMovie = MoviesTestData.FourthTestMovie();

        _filterRoute = "movies/filter";
    }

    [Fact]
    public async Task ShouldFilterMoviesByTitle()
    {
        // Arrange
        var request = new SearchMovieDto(Title: "Star");

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_firstTestMovie.Id.Value, _secondTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByTitleCaseInsensitive()
    {
        // Arrange
        var request = new SearchMovieDto(Title: "sTaR");

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_firstTestMovie.Id.Value, _secondTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByDurationMinutesFrom()
    {
        // Arrange
        var request = new SearchMovieDto(DurationMinutesFrom: 130);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_thirdTestMovie.Id.Value, _fourthTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByDurationMinutesTo()
    {
        // Arrange
        var request = new SearchMovieDto(DurationMinutesTo: 130);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_firstTestMovie.Id.Value, _secondTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByDurationMinutesInclusiveBounds()
    {
        // Arrange
        var request = new SearchMovieDto(
            DurationMinutesFrom: _secondTestMovie.DurationMinutes,
            DurationMinutesTo: _thirdTestMovie.DurationMinutes);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_secondTestMovie.Id.Value, _thirdTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByReleaseDateFrom()
    {
        // Arrange
        var request = new SearchMovieDto(ReleaseDateFrom: new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_thirdTestMovie.Id.Value, _fourthTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByReleaseDateTo()
    {
        // Arrange
        var request = new SearchMovieDto(ReleaseDateTo: new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_firstTestMovie.Id.Value, _secondTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByReleaseDateInclusiveBounds()
    {
        // Arrange
        var request = new SearchMovieDto(
            ReleaseDateFrom: _secondTestMovie.ReleaseDate,
            ReleaseDateTo: _thirdTestMovie.ReleaseDate);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_secondTestMovie.Id.Value, _thirdTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByAgeRating()
    {
        // Arrange
        var request = new SearchMovieDto(AgeRating: AgeRating.PG13);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_secondTestMovie.Id.Value, _thirdTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByCreatedAtFrom()
    {
        // Arrange
        var request = new SearchMovieDto(CreatedAtFrom: _thirdCreatedAt);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_thirdTestMovie.Id.Value, _fourthTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByCreatedAtTo()
    {
        // Arrange
        var request = new SearchMovieDto(CreatedAtTo: _secondCreatedAt);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_firstTestMovie.Id.Value, _secondTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldFilterMoviesByMultipleParameters()
    {
        // Arrange
        var request = new SearchMovieDto(
            Title: "Star",
            AgeRating: AgeRating.PG13,
            DurationMinutesFrom: 100);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([_secondTestMovie.Id.Value]);
    }

    [Fact]
    public async Task ShouldReturnAllMoviesWhenFilterIsEmpty()
    {
        // Arrange
        var request = new SearchMovieDto();

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Select(x => x.Id).Should().BeEquivalentTo([
            _firstTestMovie.Id.Value,
            _secondTestMovie.Id.Value,
            _thirdTestMovie.Id.Value,
            _fourthTestMovie.Id.Value
        ]);
    }

    [Fact]
    public async Task ShouldReturnEmptyListWhenNoMoviesMatchFilter()
    {
        // Arrange
        var request = new SearchMovieDto(Title: "NonExistentMovieTitle", AgeRating: AgeRating.NC17);

        // Act
        var response = await Client.PostAsJsonAsync(_filterRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Should().BeEmpty();
    }

    public async Task InitializeAsync()
    {
        await Context.Movies.AddRangeAsync(_firstTestMovie, _secondTestMovie, _thirdTestMovie, _fourthTestMovie);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        _secondCreatedAt = (await Context.Movies.AsNoTracking()
            .SingleAsync(x => x.Id == _secondTestMovie.Id)).CreatedAt;
        _thirdCreatedAt = (await Context.Movies.AsNoTracking()
            .SingleAsync(x => x.Id == _thirdTestMovie.Id)).CreatedAt;
    }

    public async Task DisposeAsync()
    {
        Context.Movies.RemoveRange(Context.Movies);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}
