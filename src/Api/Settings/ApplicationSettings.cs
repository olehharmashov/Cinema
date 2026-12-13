namespace Api.Settings;

public class ApplicationSettings
{
    public ConnectionStringsSettings ConnectionStrings { get; init; } = new();
}

public class ConnectionStringsSettings
{
    public string DefaultConnection { get; init; } = string.Empty;
}
