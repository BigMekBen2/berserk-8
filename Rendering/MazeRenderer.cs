using Raylib_cs;

namespace Berserk8.Rendering;

public static class MazeRenderer
{
    public static void Render(MazeData maze)
    {
        Raylib.DrawRectangleLinesEx(
            new Rectangle(0, 0, RoomRenderer.LogicalW, RoomRenderer.LogicalH),
            4f, PlayerColors.CrtGreen);

        foreach (var gap in maze.ExitGaps)
            Raylib.DrawRectangleRec(gap, Color.Black);

        foreach (var wall in maze.Walls)
            Raylib.DrawLineEx(wall.Start, wall.End, wall.Thickness, PlayerColors.CrtGreen);
    }
}
