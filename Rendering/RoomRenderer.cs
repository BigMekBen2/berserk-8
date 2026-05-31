using System.Numerics;
using Raylib_cs;

namespace Berserk8.Rendering;

public class RoomRenderer
{
    public const int LogicalW = 960;
    public const int LogicalH = 510;

    private readonly Dictionary<RoomId, RenderTexture2D> _textures = new();

    public void RenderRoom(RoomState room,
        IEnumerable<RoomId>? visitedRooms = null,
        Dictionary<RoomId, List<Color>>? playerMap = null)
    {
        var tex = GetOrCreate(room.Id);
        Raylib.BeginTextureMode(tex);
        Raylib.ClearBackground(Color.Black);

        MazeRenderer.Render(room.Maze);

        foreach (var b in room.Bullets)
            AvatarRenderer.DrawBullet(b.Position.X, b.Position.Y, b.Color);

        foreach (var r in room.Robots)
        {
            if (r.Alive)
                AvatarRenderer.DrawRobot(r.Position.X, r.Position.Y, Raylib.GetTime());
            else if (r.ExplodeTimer > 0)
                AvatarRenderer.DrawExplosion(r.Position.X, r.Position.Y, 1f - r.ExplodeTimer / 0.5f);
        }

        if (room.Otto.Active)
            AvatarRenderer.DrawOtto(room.Otto.Position.X, room.Otto.Position.Y, (float)Raylib.GetTime());

        foreach (var p in room.Players)
            AvatarRenderer.DrawBerserkMan(p.Position.X, p.Position.Y, p.Color, p.FacingDir, p.FadeAlpha);

        DrawRoomLabel(room.Id);
        MinimapRenderer.Render(room.Id,
            new Rectangle(LogicalW - 84, LogicalH - 84, 80, 80),
            visitedRooms, playerMap);

        Raylib.EndTextureMode();
    }

    public void BlitToPanel(RoomId id, Rectangle panelRect)
    {
        if (!_textures.TryGetValue(id, out var tex)) return;
        var src = new Rectangle(0, 0, LogicalW, -LogicalH);
        Raylib.DrawTexturePro(tex.Texture, src, panelRect, Vector2.Zero, 0f, Color.White);
    }

    public static void DrawDividers(Dictionary<RoomId, Rectangle> panelRects)
    {
        foreach (var rect in panelRects.Values)
            Raylib.DrawRectangle((int)rect.X - PanelLayout.Div, (int)rect.Y,
                PanelLayout.Div, (int)rect.Height, PlayerColors.CrtGreen);
    }

    public void UnloadAll()
    {
        foreach (var tex in _textures.Values) Raylib.UnloadRenderTexture(tex);
        _textures.Clear();
    }

    public void UnloadRoom(RoomId id)
    {
        if (_textures.Remove(id, out var tex)) Raylib.UnloadRenderTexture(tex);
    }

    private RenderTexture2D GetOrCreate(RoomId id)
    {
        if (_textures.TryGetValue(id, out var existing)) return existing;
        var tex = Raylib.LoadRenderTexture(LogicalW, LogicalH);
        _textures[id] = tex;
        return tex;
    }

    private static void DrawRoomLabel(RoomId id) =>
        Raylib.DrawText($"[{id.Col},{id.Row}]", 6, 6, 14, new Color((byte)0, (byte)80, (byte)0, (byte)180));
}
