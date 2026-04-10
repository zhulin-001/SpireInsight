namespace SpireInsight;

public static class DebugPatch
{
    public static bool VerboseLoggingEnabled { get; private set; }

    public static void EnableVerboseLogging(bool enabled)
    {
        VerboseLoggingEnabled = enabled;
        Logger.Info($"Verbose logging set to {enabled}.");
    }
}
