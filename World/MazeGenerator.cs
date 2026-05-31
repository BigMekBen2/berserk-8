using System.Numerics;

namespace Berserk8;

public static class MazeGenerator
{
    public const int   COLS   = 24;
    public const int   ROWS   = 12;
    public const float CELL_W = 960f / COLS;  // 40px
    public const float CELL_H = 510f / ROWS;  // 42.5px

    public static MazeData Generate(RoomId id)
    {
        var rng = new Random(HashCode.Combine(id.Col, id.Row));

        // Grid of removed walls: true = passage exists
        bool[,] passN = new bool[COLS, ROWS]; // passage going north from cell
        bool[,] passE = new bool[COLS, ROWS]; // passage going east from cell

        // Recursive backtracker
        bool[,] visited = new bool[COLS, ROWS];
        var stack = new Stack<(int c, int r)>();
        stack.Push((rng.Next(COLS), rng.Next(ROWS)));
        visited[stack.Peek().c, stack.Peek().r] = true;

        while (stack.Count > 0)
        {
            var (c, r) = stack.Peek();
            var neighbors = new List<(int dc, int dr)>();
            if (r > 0       && !visited[c, r-1]) neighbors.Add(( 0,-1));
            if (r < ROWS-1  && !visited[c, r+1]) neighbors.Add(( 0, 1));
            if (c > 0       && !visited[c-1, r]) neighbors.Add((-1, 0));
            if (c < COLS-1  && !visited[c+1, r]) neighbors.Add(( 1, 0));

            if (neighbors.Count == 0) { stack.Pop(); continue; }

            var (dc, dr) = neighbors[rng.Next(neighbors.Count)];
            int nc = c + dc, nr = r + dr;
            visited[nc, nr] = true;
            if (dr == -1) passN[c,  r]  = true;
            if (dr ==  1) passN[nc, nr] = true;
            if (dc ==  1) passE[c,  r]  = true;
            if (dc == -1) passE[nc, nr] = true;
            stack.Push((nc, nr));
        }

        var data = new MazeData();

        // Build wall segments from remaining walls
        for (int r = 0; r < ROWS; r++)
        for (int c = 0; c < COLS; c++)
        {
            float x = c * CELL_W, y = r * CELL_H;
            // North wall of cell (skip if passage)
            if (r > 0 && !passN[c, r])
                data.Walls.Add(Seg(x, y, x + CELL_W, y));
            // East wall of cell (skip if passage)
            if (c < COLS-1 && !passE[c, r])
                data.Walls.Add(Seg(x + CELL_W, y, x + CELL_W, y + CELL_H));
        }

        // Exit gaps — carve center 2 cells on each side
        float gapX = CELL_W * 11;
        float gapY = CELL_H * 5;
        float gapW = CELL_W * 2;
        float gapH = CELL_H * 2;

        data.ExitGaps[0] = new Raylib_cs.Rectangle(gapX, 0,          gapW, 4f);          // North
        data.ExitGaps[1] = new Raylib_cs.Rectangle(gapX, 510f - 4f,  gapW, 4f);          // South
        data.ExitGaps[2] = new Raylib_cs.Rectangle(960f - 4f, gapY,  4f,   gapH);        // East
        data.ExitGaps[3] = new Raylib_cs.Rectangle(0,         gapY,  4f,   gapH);        // West

        // Remove wall segments that overlap the exit gaps
        data.Walls.RemoveAll(w => WallInGap(w, data.ExitGaps));

        return data;
    }

    private static WallSegment Seg(float x1, float y1, float x2, float y2) =>
        new WallSegment { Start = new Vector2(x1, y1), End = new Vector2(x2, y2), Thickness = 4f };

    private static bool WallInGap(WallSegment w, Raylib_cs.Rectangle[] gaps)
    {
        foreach (var gap in gaps)
        {
            // Rough overlap: midpoint of wall inside gap rect
            float mx = (w.Start.X + w.End.X) / 2f;
            float my = (w.Start.Y + w.End.Y) / 2f;
            if (mx >= gap.X && mx <= gap.X + gap.Width &&
                my >= gap.Y && my <= gap.Y + gap.Height)
                return true;
        }
        return false;
    }
}
