namespace SpireInsight;

public sealed class BuildProfileManager
{
    private readonly List<BuildProfile> profiles =
    [
        new BuildProfile("starter-ironclad", "Starter Ironclad", "Balanced early-game profile.")
    ];

    private string? selectedProfileId = "starter-ironclad";

    public IReadOnlyList<BuildProfile> GetProfiles()
    {
        return profiles;
    }

    public BuildProfile? GetSelectedProfile()
    {
        return profiles.FirstOrDefault(profile => profile.Id == selectedProfileId);
    }

    public void SelectProfile(string profileId)
    {
        selectedProfileId = profileId;
    }
}

public sealed record BuildProfile(
    string Id,
    string DisplayName,
    string Summary);
