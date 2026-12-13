using Domain.Genres;

namespace Tests.Data.Genres;

public static class GenresTestData
{
    public static Genre FirstTestGenre() => Genre.New(GenreId.New(), "Sci-Fi");
    public static Genre SecondTestGenre() => Genre.New(GenreId.New(), "Action");
    public static Genre ThirdTestGenre() => Genre.New(GenreId.New(), "Drama");
}
