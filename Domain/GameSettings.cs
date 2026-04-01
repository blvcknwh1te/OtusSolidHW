namespace OtusSolid.Domain;

public sealed class GameSettings
{
    public required int MinNumber { get; init; }

    public required int MaxNumber { get; init; }

    public required int MaxAttempts { get; init; }
}
