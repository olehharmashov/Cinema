namespace Domain.Movies;

public record MovieAttributes
{
    public string? Director { get; init; }
    public string? Country { get; init; }
    public string? Language { get; init; }
    public decimal? BudgetMillions { get; init; }

    public static MovieAttributes Empty() => new();
}
