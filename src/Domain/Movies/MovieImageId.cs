namespace Domain.Movies;

public record MovieImageId(Guid Value)
{
    public static MovieImageId Empty() => new(Guid.Empty);
    public static MovieImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
