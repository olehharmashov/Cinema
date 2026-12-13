using Domain.Movies;

namespace Tests.Data.Movies;

public static class MoviesTestData
{
    public static Movie FirstTestMovie() => Movie.New(
        MovieId.New(),
        "First test movie",
        120,
        new DateTime(2020, 1, 15, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.PG13);

    public static Movie SecondTestMovie() => Movie.New(
        MovieId.New(),
        "Second test movie",
        95,
        new DateTime(2015, 6, 20, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.PG);

    public static Movie ThirdTestMovie() => Movie.New(
        MovieId.New(),
        "Third test movie",
        145,
        new DateTime(2022, 11, 5, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.R);
}
