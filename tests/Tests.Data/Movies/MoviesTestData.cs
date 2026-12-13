using Domain.Movies;

namespace Tests.Data.Movies;

public static class MoviesTestData
{
    public static Movie FirstTestMovie() => Movie.New(
        MovieId.New(),
        "Star Odyssey",
        "A crew travels across uncharted space to save humanity.",
        95,
        new DateTime(2010, 5, 10, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.PG,
        new MovieAttributes
        {
            Director = "Alice Carter",
            Country = "USA",
            Language = "English",
            BudgetMillions = 85.5m
        });

    public static Movie SecondTestMovie() => Movie.New(
        MovieId.New(),
        "Starlight Express",
        "An interstellar train race against time through nebula storms.",
        120,
        new DateTime(2015, 8, 20, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.PG13,
        new MovieAttributes
        {
            Director = "David Miller",
            Country = "UK",
            Language = "English",
            BudgetMillions = 120m
        });

    public static Movie ThirdTestMovie() => Movie.New(
        MovieId.New(),
        "Dark Horizon",
        "Explorers uncover an ancient signal beneath an icy ocean.",
        150,
        new DateTime(2020, 3, 15, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.PG13,
        new MovieAttributes
        {
            Director = "Elena Novak",
            Country = "Canada",
            Language = "English",
            BudgetMillions = 160m
        });

    public static Movie FourthTestMovie() => Movie.New(
        MovieId.New(),
        "Midnight Runner",
        "A courier races across a neon metropolis before dawn.",
        180,
        new DateTime(2023, 11, 1, 0, 0, 0, DateTimeKind.Utc),
        AgeRating.R,
        new MovieAttributes
        {
            Director = "Kenji Sato",
            Country = "Japan",
            Language = "Japanese",
            BudgetMillions = 65m
        });
}
