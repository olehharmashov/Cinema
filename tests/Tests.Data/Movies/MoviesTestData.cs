using Domain.Movies;

namespace Tests.Data.Movies;

public static class MoviesTestData
{
    public static Movie FirstTestMovie() => Movie.New(
        MovieId.New(),
        "Star Odyssey",
        95,
        new DateTime(2010, 5, 10, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.PG);

    public static Movie SecondTestMovie() => Movie.New(
        MovieId.New(),
        "Starlight Express",
        120,
        new DateTime(2015, 8, 20, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.PG13);

    public static Movie ThirdTestMovie() => Movie.New(
        MovieId.New(),
        "Dark Horizon",
        150,
        new DateTime(2020, 3, 15, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.PG13);

    public static Movie FourthTestMovie() => Movie.New(
        MovieId.New(),
        "Midnight Runner",
        180,
        new DateTime(2023, 11, 1, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.R);
}
