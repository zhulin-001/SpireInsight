using System.Linq;

namespace SpireInsight;

public sealed class RecommendationService
{
    private static readonly string[] CandidateRewards =
    {
        "reward_attack_upgrade",
        "reward_block_scaling",
        "reward_draw_engine",
        "reward_strength_payoff"
    };

    private readonly ScoreEngine scoreEngine;
    private readonly BuildProfileManager buildProfileManager;

    public RecommendationService(ScoreEngine scoreEngine, BuildProfileManager buildProfileManager)
    {
        this.scoreEngine = scoreEngine;
        this.buildProfileManager = buildProfileManager;
    }

    public IReadOnlyList<RewardRecommendation> GetRecommendations(RunState runState)
    {
        BuildProfile? profile = buildProfileManager.GetSelectedProfile();

        return CandidateRewards
            .Select(rewardId => new RewardRecommendation(
                rewardId,
                scoreEngine.ScoreReward(rewardId, runState, profile),
                "Placeholder rationale. Replace with rules-based explanations."))
            .OrderByDescending(item => item.Score)
            .Take(3)
            .ToArray();
    }
}

public sealed record RewardRecommendation(
    string RewardId,
    double Score,
    string Reason);
