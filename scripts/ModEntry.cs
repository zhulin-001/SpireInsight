using Godot;

namespace SpireInsight;

public partial class ModEntry : Node
{
    public override void _Ready()
    {
        // 模组加载完成后，只输出一条最小启动日志，避免引入额外逻辑。
        GD.Print("Spire Insight 已加载");
    }
}
