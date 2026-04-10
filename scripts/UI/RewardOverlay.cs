namespace SpireInsight;

public sealed class RewardOverlay
{
    public IReadOnlyList<RewardRecommendation> LastRendered { get; private set; } = Array.Empty<RewardRecommendation>();

    public void Show(IReadOnlyList<RewardRecommendation> recommendations)
    {
        LastRendered = recommendations;
        Logger.Info($"Overlay refreshed with {recommendations.Count} recommendation(s).");
    }
}
