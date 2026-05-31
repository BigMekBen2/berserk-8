using System.Numerics;

namespace Berserk8;

public class WorldState
{
    public Dictionary<RoomId, RoomState> Rooms = new();
    private int _nextRoomNumber = 1;

    public RoomState GetOrCreate(RoomId id)
    {
        if (Rooms.TryGetValue(id, out var existing)) return existing;
        var room = new RoomState
        {
            Id         = id,
            Maze       = MazeGenerator.Generate(id),
            RoomNumber = _nextRoomNumber++,
            OttoTimer  = 18f,
        };
        SpawnRobots(room);
        Rooms[id] = room;
        return room;
    }

    public IEnumerable<RoomState> ActiveRooms =>
        Rooms.Values.Where(r => r.Players.Any(p => p.IsAlive));

    private static void SpawnRobots(RoomState room)
    {
        int count = Math.Min(2 + (int)(room.RoomNumber * 0.5f), 12);
        var rng = new Random(HashCode.Combine(room.Id.Col, room.Id.Row, 1));
        for (int i = 0; i < count; i++)
        {
            room.Robots.Add(new Robot
            {
                Position     = new Vector2(80f + rng.NextSingle() * 800f, 80f + rng.NextSingle() * 350f),
                Velocity     = new Vector2((rng.NextSingle() - 0.5f) * 80f, (rng.NextSingle() - 0.5f) * 80f),
                ShootCooldown = 1f + rng.NextSingle() * 2f,
            });
        }
    }
}

public static class CollisionHelper
{
    private const float PlayerRadius = 10f;
    private const float BulletRadius = 3f;

    public static bool CollidesWithWall(Vector2 pos, MazeData maze, float radius = PlayerRadius)
    {
        if (pos.X < 4 || pos.X > Rendering.RoomRenderer.LogicalW - 4 ||
            pos.Y < 4 || pos.Y > Rendering.RoomRenderer.LogicalH - 4)
            return true;

        foreach (var wall in maze.Walls)
        {
            if (PointToSegmentDistance(pos, wall.Start, wall.End) < radius + wall.Thickness / 2f)
                return true;
        }
        return false;
    }

    public static bool BulletCollidesWithWall(Vector2 pos, MazeData maze)
        => CollidesWithWall(pos, maze, BulletRadius);

    private static float PointToSegmentDistance(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a, ap = p - a;
        float t = Math.Clamp(Vector2.Dot(ap, ab) / Vector2.Dot(ab, ab), 0f, 1f);
        return Vector2.Distance(p, a + t * ab);
    }
}
