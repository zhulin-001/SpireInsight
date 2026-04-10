namespace SpireInsight;

public sealed class ScoreEngine
{
    public double ScoreReward(string rewardId, RunState runState, BuildProfile? profile)
    {
        double archetypeBonus = profile is null ? 0.0 : 5.0;
        double cardCountBonus = runState.Cards.Count * 0.25;
        double relicBonus = runState.Relics.Count * 0.5;
        double rewardBias = rewardId.Length % 7;

        return archetypeBonus + cardCountBonus + relicBonus + rewardBias;
    }
}
