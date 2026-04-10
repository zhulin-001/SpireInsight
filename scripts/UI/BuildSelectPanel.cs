namespace SpireInsight;

public sealed class BuildSelectPanel
{
    public IReadOnlyList<BuildProfile> Profiles { get; private set; } = Array.Empty<BuildProfile>();

    public string? SelectedProfileId { get; private set; }

    public void SetProfiles(IReadOnlyList<BuildProfile> buildProfiles)
    {
        Profiles = buildProfiles;
        SelectedProfileId = buildProfiles.FirstOrDefault()?.Id;
    }
}
