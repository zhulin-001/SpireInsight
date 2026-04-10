namespace SpireInsight;

public static class Logger
{
    public static void Info(string message)
    {
        Console.WriteLine($"[{DateTime.UtcNow:O}] [INFO] {message}");
    }

    public static void Warn(string message)
    {
        Console.WriteLine($"[{DateTime.UtcNow:O}] [WARN] {message}");
    }

    public static void Error(string message)
    {
        Console.WriteLine($"[{DateTime.UtcNow:O}] [ERROR] {message}");
    }
}
