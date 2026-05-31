using Raylib_cs;

namespace Berserk8.Rendering;

public static class MinimapRenderer
{
    public static void Render(RoomId currentRoom, Rectangle bounds,
        IEnumerable<RoomId>? visitedRooms = null,
        Dictionary<RoomId, List<Color>>? playerPositions = null)
    {
        Raylib.DrawRectangleRec(bounds, new Color((byte)0, (byte)10, (byte)0, (byte)200));
        if (visitedRooms == null) return;

        var visited = visitedRooms.ToList();
        if (visited.Count == 0) return;

        int minC = visited.Min(r => r.Col), maxC = visited.Max(r => r.Col);
        int minR = visited.Min(r => r.Row), maxR = visited.Max(r => r.Row);
        int rangeC = Math.Max(maxC - minC + 1, 1);
        int rangeR = Math.Max(maxR - minR + 1, 1);

        float dotW = Math.Min(bounds.Width  / rangeC, 8f);
        float dotH = Math.Min(bounds.Height / rangeR, 8f);

        foreach (var room in visited)
        {
            float rx = bounds.X + (room.Col - minC) * dotW;
            float ry = bounds.Y + (room.Row - minR) * dotH;
            bool isCurrent = room.Equals(currentRoom);

            Raylib.DrawRectangle((int)rx, (int)ry, (int)dotW - 1, (int)dotH - 1,
                isCurrent ? PlayerColors.CrtGreen : new Color((byte)0, (byte)60, (byte)0, (byte)255));

            if (isCurrent)
                Raylib.DrawRectangleLinesEx(new Rectangle(rx, ry, dotW - 1, dotH - 1), 1f, PlayerColors.CrtGreen);

            if (playerPositions != null && playerPositions.TryGetValue(room, out var colors))
                foreach (var (col, ci) in colors.Select((c, i) => (c, i)))
                    Raylib.DrawPixel((int)rx + ci * 2, (int)ry, col);
        }
    }
}
