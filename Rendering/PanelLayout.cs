using Raylib_cs;

namespace Berserk8.Rendering;

public static class PanelLayout
{
    public const int ScreenW = 3840;
    public const int ScreenH = 2160;
    public const int HudH    = 120;
    public const int PlayH   = ScreenH - HudH;
    public const int Div     = 4;

    public static (int cols, int rows) GridFor(int roomCount) => roomCount switch
    {
        1 => (1, 1),
        2 => (2, 1),
        3 => (3, 1),
        4 => (2, 2),
        5 => (3, 2),
        6 => (3, 2),
        7 => (4, 2),
        _ => (4, 2),
    };

    public static Dictionary<RoomId, Rectangle> ComputeRects(List<RoomId> sortedRoomIds)
    {
        int count = sortedRoomIds.Count;
        if (count == 0) return new();

        var (cols, rows) = GridFor(count);
        var result = new Dictionary<RoomId, Rectangle>();

        int panelW = (ScreenW - Div * (cols - 1)) / cols;
        int panelH = (PlayH  - Div * (rows - 1)) / rows;

        for (int i = 0; i < count; i++)
        {
            int col = i % cols;
            int row = i / cols;
            int x   = col * (panelW + Div);
            int y   = row * (panelH + Div);
            result[sortedRoomIds[i]] = new Rectangle(x, y, panelW, panelH);
        }
        return result;
    }
}
