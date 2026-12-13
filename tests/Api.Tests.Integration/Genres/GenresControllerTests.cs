using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Genres;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Genres;
using Xunit;

namespace Api.Tests.Integration.Genres;

public class GenresControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Genre _firstTestGenre;
    private readonly Genre _secondTestGenre;
    private readonly string _baseRoute;

    public GenresControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestGenre = GenresTestData.FirstTestGenre();
        _secondTestGenre = GenresTestData.SecondTestGenre();
        _baseRoute = "genres";
    }

    [Fact]
    public async Task ShouldCreateGenre()
    {
        // Arrange
        var request = new CreateGenreDto(_firstTestGenre.Name);

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<GenreDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();

        var dbGenre = await Context.Genres.FirstOrDefaultAsync(x => x.Id == new GenreId(responseDto!.Id));
        dbGenre.Should().NotBeNull();
        dbGenre!.Name.Should().Be(_firstTestGenre.Name);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseNameAlreadyTaken()
    {
        // Arrange
        var request = new CreateGenreDto(_secondTestGenre.Name);

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbGenre = await Context.Genres.SingleAsync(x => x.Name == _secondTestGenre.Name);
        dbGenre.Id.Should().Be(_secondTestGenre.Id);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateGenreDto("");

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request, TestExtensions.JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var genresCount = await Context.Genres.CountAsync();
        genresCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldGetGenreById()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/{_secondTestGenre.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<GenreDto>(TestExtensions.JsonOptions);
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestGenre.Id.Value);
        responseDto.Name.Should().Be(_secondTestGenre.Name);
    }

    [Fact]
    public async Task ShouldNotGetGenreBecauseGenreNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/{GenreId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Genres.AddAsync(_secondTestGenre);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Genres.RemoveRange(Context.Genres);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}
