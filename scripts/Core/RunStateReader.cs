namespace SpireInsight;

public sealed class RunStateReader
{
    public RunState ReadCurrent()
    {
        return new RunState(
            Character: "Ironclad",
            Floor: 1,
            Cards: Array.Empty<string>(),
            Relics: Array.Empty<string>());
    }
}

public sealed record RunState(
    string Character,
    int Floor,
    IReadOnlyList<string> Cards,
    IReadOnlyList<string> Relics);
