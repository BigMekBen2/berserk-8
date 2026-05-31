using System.Numerics;
using Raylib_cs;

namespace Berserk8.Rendering;

public static class AvatarRenderer
{
    public static void DrawBerserkMan(float x, float y, Color color, int dir, float alpha)
    {
        byte a = (byte)(alpha * 255f);
        var c  = new Color(color.R, color.G, color.B, a);
        var dc = new Color((byte)Math.Clamp(color.R - 40, 0, 255),
                           (byte)Math.Clamp(color.G - 40, 0, 255),
                           (byte)Math.Clamp(color.B - 40, 0, 255), a);

        int ix = (int)x, iy = (int)y;

        // Body
        Raylib.DrawRectangle(ix - 4, iy - 16, 8, 12, c);
        // Head
        Raylib.DrawCircle(ix, iy - 20, 5f, c);

        // Arms (dir encodes facing angle, 0=right CCW)
        float angle = dir * MathF.PI / 4f;
        var armDir  = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        Raylib.DrawLine(ix, iy - 12, ix + (int)(armDir.X * 10), iy - 12 + (int)(armDir.Y * 10), dc);
        Raylib.DrawLine(ix, iy - 12, ix - (int)(armDir.X * 10), iy - 12 - (int)(armDir.Y * 10), dc);

        // Legs
        Raylib.DrawLine(ix - 3, iy - 4, ix - 5, iy + 6, dc);
        Raylib.DrawLine(ix + 3, iy - 4, ix + 5, iy + 6, dc);
    }

    public static void DrawExplosion(float x, float y, float progress)
    {
        float radius = progress * 24f;
        byte  alpha  = (byte)((1f - progress) * 255f);
        Raylib.DrawCircleLines((int)x, (int)y, radius, new Color(PlayerColors.CrtGreen.R,
            PlayerColors.CrtGreen.G, PlayerColors.CrtGreen.B, alpha));
    }

    public static void DrawRobot(float x, float y, double time)
    {
        int ix = (int)x, iy = (int)y;
        var green = PlayerColors.CrtGreen;
        // Body
        Raylib.DrawRectangle(ix - 8, iy - 16, 16, 12, green);
        // Head
        Raylib.DrawRectangle(ix - 5, iy - 26, 10, 10, green);
        // Eyes
        Raylib.DrawRectangle(ix - 4, iy - 24, 3, 3, Color.Black);
        Raylib.DrawRectangle(ix + 1, iy - 24, 3, 3, Color.Black);
        // Legs
        Raylib.DrawRectangle(ix - 6, iy - 4, 4, 8, green);
        Raylib.DrawRectangle(ix + 2, iy - 4, 4, 8, green);
    }

    public static void DrawOtto(float x, float y, float time)
    {
        int ix = (int)x, iy = (int)y;
        // Smiley face — bounce bob
        float bob = MathF.Sin(time * 8f) * 3f;
        iy += (int)bob;
        Raylib.DrawCircle(ix, iy, 16f, Color.Yellow);
        Raylib.DrawCircle(ix - 5, iy - 4, 3f, Color.Black);
        Raylib.DrawCircle(ix + 5, iy - 4, 3f, Color.Black);
        // Smile (8 line segments)
        for (int i = 0; i < 8; i++)
        {
            float a1 = MathF.PI * 0.1f + i * MathF.PI * 0.1f;
            float a2 = a1 + MathF.PI * 0.1f;
            Raylib.DrawLine(
                ix + (int)(MathF.Cos(a1) * 10),
                iy + (int)(MathF.Sin(a1) * 10),
                ix + (int)(MathF.Cos(a2) * 10),
                iy + (int)(MathF.Sin(a2) * 10),
                Color.Black);
        }
    }

    public static void DrawBullet(float x, float y, Color color)
        => Raylib.DrawCircle((int)x, (int)y, 3f, color);
}
