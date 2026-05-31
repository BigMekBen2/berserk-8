using Raylib_cs;

namespace Berserk8.Rendering;

public static class HUDRenderer
{
    public const int HudY  = PanelLayout.ScreenH - PanelLayout.HudH;
    public const int SlotW = PanelLayout.ScreenW / 8;

    public static void Render(IReadOnlyList<BerserkPlayer> players)
    {
        Raylib.DrawRectangle(0, HudY, PanelLayout.ScreenW, PanelLayout.HudH, PlayerColors.DarkGreen);
        Raylib.DrawLine(0, HudY, PanelLayout.ScreenW, HudY, PlayerColors.CrtGreen);

        for (int i = 0; i < 8; i++)
        {
            int sx = i * SlotW;
            var p  = i < players.Count ? players[i] : null;

            if (i > 0)
                Raylib.DrawLine(sx, HudY, sx, PanelLayout.ScreenH,
                    new Color((byte)0, (byte)40, (byte)0, (byte)255));

            if (p == null) continue;

            Raylib.DrawRectangle(sx, HudY, 3, PanelLayout.HudH, p.Color);

            var nameColor = p.IsAlive
                ? PlayerColors.CrtGreen
                : new Color((byte)34, (byte)85, (byte)34, (byte)255);

            string label = string.IsNullOrWhiteSpace(p.Initials)
                ? $"P{p.PlayerId + 1}"
                : $"{p.Initials.Trim()} P{p.PlayerId + 1}";
            Raylib.DrawText(label, sx + 12, HudY + 12, 28, nameColor);

            Raylib.DrawText(p.Score.ToString("D6"), sx + 12, HudY + 48, 22,
                p.IsAlive
                    ? PlayerColors.CrtGreen
                    : new Color((byte)20, (byte)60, (byte)20, (byte)255));

            for (int l = 0; l < 3; l++)
            {
                var lifeColor = l < p.Lives ? p.Color : new Color((byte)30, (byte)30, (byte)30, (byte)255);
                Raylib.DrawCircle(sx + 14 + l * 22, HudY + 90, 8f, lifeColor);
            }
        }
    }
}
