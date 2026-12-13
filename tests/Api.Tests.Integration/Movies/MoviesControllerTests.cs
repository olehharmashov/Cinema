using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Api.Dtos;
using Domain.Genres;
using Domain.Movies;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Genres;
using Tests.Data.Movies;
using Xunit;

namespace Api.Tests.Integration.Movies;

public class MoviesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Genre _firstTestGenre;
    private readonly Genre _secondTestGenre;
    private readonly Movie _firstTestMovie;
    private readonly Movie _secondTestMovie;
    private readonly Movie _thirdTestMovie;

    private readonly string _moviesRoute;
    private readonly string _secondMovieRoute;

    public MoviesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestGenre = GenresTestData.FirstTestGenre();
        _secondTestGenre = GenresTestData.SecondTestGenre();

        _firstTestMovie = MoviesTestData.FirstTestMovie();
        _secondTestMovie = MoviesTestData.SecondTestMovie();
        _thirdTestMovie = MoviesTestData.ThirdTestMovie();

        _moviesRoute = "movies";
        _secondMovieRoute = $"movies/{_secondTestMovie.Id}";
    }

    [Fact]
    public async Task ShouldGetAllMovies()
    {
        // Act
        var response = await Client.GetAsync(_moviesRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>(TestExtensions.JsonOptions);
        movies.Should().NotBeNull();
        movies!.Should().HaveCount(1);
        movies[0].Id.Should().Be(_secondTestMovie.Id.Value);
        movies[0].Genres.Select(g => g.Id).Should().BeEquivalentTo([_firstTestGenre.Id.Value]);
    }

    [Fact]
    public async Task ShouldGetMovieById()
    {
        // Act
        var response = await Client.GetAsync(_secondMovieRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<MovieDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestMovie.Id.Value);
        responseDto.Title.Should().Be(_secondTestMovie.Title);
        responseDto.Description.Should().Be(_secondTestMovie.Description);
        responseDto.DurationMinutes.Should().Be(_secondTestMovie.DurationMinutes);
        responseDto.ReleaseDate.Should().Be(_secondTestMovie.ReleaseDate);
        responseDto.AgeRating.Should().Be(_secondTestMovie.AgeRating);
        responseDto.Genres.Select(g => g.Id).Should().BeEquivalentTo([_firstTestGenre.Id.Value]);
    }

    [Fact]
    public async Task ShouldNotGetMovieBecauseMovieNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_moviesRoute}/{MovieId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateMovie()
    {
        // Arrange
        var request = new CreateMovieDto(
            Title: _firstTestMovie.Title,
            Description: _firstTestMovie.Description,
            DurationMinutes: _firstTestMovie.DurationMinutes,
            ReleaseDate: _firstTestMovie.ReleaseDate,
            AgeRating: _firstTestMovie.AgeRating,
            GenreIds: [_firstTestGenre.Id.Value, _secondTestGenre.Id.Value],
            Attributes: MovieAttributesDto.FromDomainModel(_firstTestMovie.Attributes));

        // Act
        var response = await Client.PostAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<MovieDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();

        var dbMovie = await Context.Movies
            .Include(x => x.Genres)
            .FirstOrDefaultAsync(x => x.Id == new MovieId(responseDto!.Id));

        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(_firstTestMovie.Title);
        dbMovie.Description.Should().Be(_firstTestMovie.Description);
        dbMovie.DurationMinutes.Should().Be(_firstTestMovie.DurationMinutes);
        dbMovie.ReleaseDate.Should().Be(_firstTestMovie.ReleaseDate);
        dbMovie.AgeRating.Should().Be(_firstTestMovie.AgeRating);
        dbMovie.Attributes.Should().Be(_firstTestMovie.Attributes);
        dbMovie.Genres!.Select(x => x.GenreId).Should().BeEquivalentTo([_firstTestGenre.Id, _secondTestGenre.Id]);
    }

    [Fact]
    public async Task ShouldNotCreateMovieBecauseGenreNotFound()
    {
        // Arrange
        var missingGenreId = GenreId.New();
        var request = new CreateMovieDto(
            Title: _firstTestMovie.Title,
            Description: _firstTestMovie.Description,
            DurationMinutes: _firstTestMovie.DurationMinutes,
            ReleaseDate: _firstTestMovie.ReleaseDate,
            AgeRating: _firstTestMovie.AgeRating,
            GenreIds: [_firstTestGenre.Id.Value, missingGenreId.Value]);

        // Act
        var response = await Client.PostAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain(missingGenreId.ToString());

        var moviesCount = await Context.Movies.CountAsync();
        moviesCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotCreateMovieBecauseTitleAlreadyTaken()
    {
        // Arrange
        var request = new CreateMovieDto(
            Title: _secondTestMovie.Title,
            Description: _secondTestMovie.Description,
            DurationMinutes: _secondTestMovie.DurationMinutes,
            ReleaseDate: _secondTestMovie.ReleaseDate,
            AgeRating: _secondTestMovie.AgeRating,
            GenreIds: [_firstTestGenre.Id.Value]);

        // Act
        var response = await Client.PostAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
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
            Description: "a",
            DurationMinutes: -10,
            ReleaseDate: new DateTime(1500, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            AgeRating: AgeRating.PG13,
            GenreIds: []);

        // Act
        var response = await Client.PostAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var moviesCount = await Context.Movies.CountAsync();
        moviesCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldUpdateMovie()
    {
        // Arrange
        var request = new UpdateMovieDto(
            Id: _secondTestMovie.Id.Value,
            Title: _thirdTestMovie.Title,
            Description: _thirdTestMovie.Description,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating,
            GenreIds: [_secondTestGenre.Id.Value],
            Attributes: MovieAttributesDto.FromDomainModel(_thirdTestMovie.Attributes));

        // Act
        var response = await Client.PutAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<MovieDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestMovie.Id.Value);
        responseDto.Genres.Select(g => g.Id).Should().BeEquivalentTo([_secondTestGenre.Id.Value]);

        var dbMovie = await Context.Movies
            .Include(x => x.Genres)
            .FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);

        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(_thirdTestMovie.Title);
        dbMovie.Description.Should().Be(_thirdTestMovie.Description);
        dbMovie.DurationMinutes.Should().Be(_thirdTestMovie.DurationMinutes);
        dbMovie.ReleaseDate.Should().Be(_thirdTestMovie.ReleaseDate);
        dbMovie.AgeRating.Should().Be(_thirdTestMovie.AgeRating);
        dbMovie.Attributes.Should().Be(_thirdTestMovie.Attributes);
        dbMovie.UpdatedAt.Should().NotBeNull();
        dbMovie.Genres!.Select(x => x.GenreId).Should().BeEquivalentTo([_secondTestGenre.Id]);
    }

    [Fact]
    public async Task ShouldUpdateMovieWithSameTitle()
    {
        // Arrange
        var request = new UpdateMovieDto(
            Id: _secondTestMovie.Id.Value,
            Title: _secondTestMovie.Title,
            Description: _thirdTestMovie.Description,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating,
            GenreIds: [_firstTestGenre.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(_secondTestMovie.Title);
        dbMovie.Description.Should().Be(_thirdTestMovie.Description);
        dbMovie.DurationMinutes.Should().Be(_thirdTestMovie.DurationMinutes);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseGenreNotFound()
    {
        // Arrange
        var missingGenreId = GenreId.New();
        var request = new UpdateMovieDto(
            Id: _secondTestMovie.Id.Value,
            Title: _thirdTestMovie.Title,
            Description: _thirdTestMovie.Description,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating,
            GenreIds: [missingGenreId.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain(missingGenreId.ToString());

        var dbMovie = await Context.Movies
            .Include(x => x.Genres)
            .FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);

        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(_secondTestMovie.Title);
        dbMovie.Genres!.Select(x => x.GenreId).Should().BeEquivalentTo([_firstTestGenre.Id]);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseTitleAlreadyTaken()
    {
        // Arrange
        await Context.Movies.AddAsync(_firstTestMovie);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = new UpdateMovieDto(
            Id: _secondTestMovie.Id.Value,
            Title: _firstTestMovie.Title,
            Description: _thirdTestMovie.Description,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating,
            GenreIds: [_firstTestGenre.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var secondDbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        secondDbMovie.Should().NotBeNull();
        secondDbMovie!.Title.Should().Be(_secondTestMovie.Title);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseMovieNotFound()
    {
        // Arrange
        var request = new UpdateMovieDto(
            Id: MovieId.New().Value,
            Title: _thirdTestMovie.Title,
            Description: _thirdTestMovie.Description,
            DurationMinutes: _thirdTestMovie.DurationMinutes,
            ReleaseDate: _thirdTestMovie.ReleaseDate,
            AgeRating: _thirdTestMovie.AgeRating,
            GenreIds: [_firstTestGenre.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateMovieDto(
            Id: _secondTestMovie.Id.Value,
            Title: "",
            Description: "",
            DurationMinutes: 0,
            ReleaseDate: new DateTime(1500, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            AgeRating: AgeRating.G,
            GenreIds: []);

        // Act
        var response = await Client.PutAsJsonAsync(_moviesRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().NotBeNull();
        dbMovie!.Title.Should().Be(_secondTestMovie.Title);
    }

    [Fact]
    public async Task ShouldDeleteMovie()
    {
        // Arrange
        var image = MovieImage.New(_secondTestMovie.Id, "poster.jpg");
        await Context.MovieImages.AddAsync(image);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync(_secondMovieRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id)).Should().BeNull();
        (await Context.MovieGenres.Where(x => x.MovieId == _secondTestMovie.Id).ToListAsync()).Should().BeEmpty();
        (await Context.MovieImages.Where(x => x.MovieId == _secondTestMovie.Id).ToListAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotDeleteMovieBecauseMovieNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_moviesRoute}/{MovieId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbMovie = await Context.Movies.FirstOrDefaultAsync(x => x.Id == _secondTestMovie.Id);
        dbMovie.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldUploadMovieImage()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        using var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes("fake-image-bytes"));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", "poster.png");

        // Act
        var response = await Client.PostAsync($"{_secondMovieRoute}/images", content);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<MovieImageDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();
        responseDto!.MovieId.Should().Be(_secondTestMovie.Id.Value);
        responseDto.OriginalName.Should().Be("poster.png");
        responseDto.FilePath.Should().Be($"{_secondTestMovie.Id}/{responseDto.Id}.png");

        var dbImage = await Context.MovieImages.FirstOrDefaultAsync(x => x.Id == new MovieImageId(responseDto.Id));
        dbImage.Should().NotBeNull();
        dbImage!.OriginalName.Should().Be("poster.png");
        dbImage.MovieId.Should().Be(_secondTestMovie.Id);
    }

    [Fact]
    public async Task ShouldNotUploadMovieImageBecauseMovieNotFound()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        using var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes("fake-image-bytes"));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", "poster.png");

        // Act
        var response = await Client.PostAsync($"{_moviesRoute}/{MovieId.New()}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Genres.AddRangeAsync(_firstTestGenre, _secondTestGenre);
        await Context.Movies.AddAsync(_secondTestMovie);
        await Context.MovieGenres.AddAsync(MovieGenre.New(_secondTestMovie.Id, _firstTestGenre.Id));
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.MovieImages.RemoveRange(Context.MovieImages);
        Context.MovieGenres.RemoveRange(Context.MovieGenres);
        Context.Movies.RemoveRange(Context.Movies);
        Context.Genres.RemoveRange(Context.Genres);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}
