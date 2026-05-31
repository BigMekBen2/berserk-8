using System.Numerics;
using Raylib_cs;
using RaylibCoop;
using Berserk8.Rendering;

namespace Berserk8.Scenes;

public class GameScene : IScene
{
    private readonly RaylibCoop.InputManager _inputMgr;
    private readonly SceneManager _scenes;
    private readonly List<BerserkPlayer> _allPlayers;

    private WorldState   _world       = new();
    private PanelAnimator _panelAnim  = new();
    private RoomRenderer  _roomRend   = new();
    private Dictionary<RoomId, Rectangle> _panelRects = new();

    public GameScene(RaylibCoop.InputManager inputMgr, SceneManager scenes, List<BerserkPlayer> players)
    {
        _inputMgr   = inputMgr;
        _scenes     = scenes;
        _allPlayers = players;
    }

    public void OnEnter()
    {
        var startRoom = _world.GetOrCreate(new RoomId(0, 0));
        foreach (var p in _allPlayers)
        {
            p.Position = new Vector2(480f, 255f);
            p.Lives    = 3;
            p.Score    = 0;
            startRoom.Players.Add(p);
        }
        RecalculatePanels();
    }

    public void OnExit() => _roomRend.UnloadAll();

    public void Update(float dt, Dictionary<int, ControllerState> input)
    {
        foreach (var room in _world.ActiveRooms.ToList())
        {
            UpdatePlayers(room, input, dt);
            UpdateRobots(room, dt);
            UpdateOtto(room, dt);
            UpdateBullets(room, dt);
            CheckCollisions(room);
            CheckExits(room);
            CheckRoomClear(room);
        }

        var newIds = _world.ActiveRooms.Select(r => r.Id)
            .OrderBy(id => id.Row).ThenBy(id => id.Col).ToList();
        if (!newIds.SequenceEqual(_panelRects.Keys.OrderBy(id => id.Row).ThenBy(id => id.Col)))
            RecalculatePanels();

        _panelAnim.Update(dt);

        // All dead → game over
        if (_allPlayers.All(p => p.Lives <= 0))
            _scenes.Swap(new GameOverScene(_inputMgr, _scenes, _allPlayers));
    }

    public void Render()
    {
        var visitedRooms = _world.Rooms.Keys.ToList();
        var playerMap = _world.Rooms.Values
            .ToDictionary(r => r.Id, r => r.Players.Select(p => p.Color).ToList());

        foreach (var room in _world.ActiveRooms.ToList())
            _roomRend.RenderRoom(room, visitedRooms, playerMap);

        Raylib.ClearBackground(Color.Black);
        foreach (var room in _world.ActiveRooms.ToList())
            _roomRend.BlitToPanel(room.Id, _panelAnim.Get(room.Id));

        RoomRenderer.DrawDividers(_panelRects);
        HUDRenderer.Render(_allPlayers);
    }

    // ── Player ───────────────────────────────────────────────────────────

    private void UpdatePlayers(RoomState room, Dictionary<int, ControllerState> input, float dt)
    {
        foreach (var p in room.Players.ToList())
        {
            if (p.InvincibilityTimer > 0) p.InvincibilityTimer -= dt;

            if (!p.IsAlive)
            {
                p.RespawnTimer -= dt;
                if (p.RespawnTimer <= 0) RespawnPlayer(p, room);
                continue;
            }
            if (p.InTransition) continue;

            var state = input.GetValueOrDefault(p.PlayerId);
            if (state == null) continue;

            float ix = state.Axes["left_stick_x"];
            float iy = state.Axes["left_stick_y"];
            if (state.DPad["left"])  ix = -1f;
            if (state.DPad["right"]) ix =  1f;
            if (state.DPad["up"])    iy = -1f;
            if (state.DPad["down"])  iy =  1f;

            const float Speed = 120f;
            p.Velocity = new Vector2(ix * Speed, iy * Speed);
            p.Position += p.Velocity * dt;
            ClampToRoom(p);

            if (p.Velocity.LengthSquared() > 1f)
                p.FacingDir = VelocityToDir(p.Velocity);

            p.ShootCooldown -= dt;
            float sx = state.Axes["right_stick_x"], sy = state.Axes["right_stick_y"];
            bool wantsShoot = (new Vector2(sx, sy).LengthSquared() > 0.25f) || state.Buttons["b"];
            if (wantsShoot && p.ShootCooldown <= 0f)
            {
                float angle = (new Vector2(sx, sy).LengthSquared() > 0.25f)
                    ? MathF.Atan2(sy, sx)
                    : p.FacingDir * MathF.PI / 4f;
                room.Bullets.Add(new Bullet
                {
                    Position  = p.Position,
                    Velocity  = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 360f,
                    Color     = p.Color,
                    Life      = 1.5f,
                    Owner     = BulletOwner.Player,
                    ShooterId = p.PlayerId,
                });
                p.ShootCooldown = 0.25f;
            }

            // Invincible alpha flicker
            p.FadeAlpha = p.InvincibilityTimer > 0
                ? 0.35f + 0.65f * (MathF.Sin(p.InvincibilityTimer * MathF.PI * 12f) * 0.5f + 0.5f)
                : 1f;
        }
    }

    private void RespawnPlayer(BerserkPlayer p, RoomState room)
    {
        p.Position           = RespawnPosition(p.LastDeathPos);
        p.RespawnTimer       = 0f;
        p.InvincibilityTimer = 3f;
        p.FadeAlpha          = 1f;
    }

    private static Vector2 RespawnPosition(Vector2 deathPos)
    {
        int lw = RoomRenderer.LogicalW, lh = RoomRenderer.LogicalH;
        var exits = new[]
        {
            new Vector2(lw / 2f, lh - 24f),
            new Vector2(lw / 2f, 24f),
            new Vector2(24f,     lh / 2f),
            new Vector2(lw - 24f, lh / 2f),
        };
        return exits.MinBy(e => Vector2.DistanceSquared(e, deathPos));
    }

    // ── Robots ───────────────────────────────────────────────────────────

    private void UpdateRobots(RoomState room, float dt)
    {
        foreach (var robot in room.Robots)
        {
            if (!robot.Alive)
            {
                if (robot.ExplodeTimer > 0) robot.ExplodeTimer -= dt;
                continue;
            }
            robot.Position += robot.Velocity * dt;
            BounceOffWalls(robot);

            if (Random.Shared.NextSingle() < 0.005f)
                robot.Velocity = RandomVelocity(60f);

            robot.ShootCooldown -= dt;
            if (robot.ShootCooldown <= 0f)
            {
                robot.ShootCooldown = 2f + Random.Shared.NextSingle() * 2f;
                var target = NearestLivingPlayer(robot.Position, room.Players);
                if (target != null)
                {
                    var dir = Vector2.Normalize(target.Position - robot.Position);
                    room.Bullets.Add(new Bullet
                    {
                        Position  = robot.Position,
                        Velocity  = dir * 160f,
                        Color     = PlayerColors.CrtGreen,
                        Life      = 2f,
                        Owner     = BulletOwner.Robot,
                        ShooterId = -1,
                    });
                }
            }
        }
    }

    // ── Otto ─────────────────────────────────────────────────────────────

    private static void UpdateOtto(RoomState room, float dt)
    {
        room.OttoTimer -= dt;
        if (!room.Otto.Active)
        {
            bool spawnNow = room.OttoTimer <= 0 || (room.Cleared && room.OttoTimer < 8f);
            if (spawnNow)
            {
                room.Otto.Active    = true;
                room.Otto.Position  = new Vector2(-20f, RoomRenderer.LogicalH / 2f);
                room.Otto.Speed     = 80f;
                room.Otto.ActiveTime = 0f;
            }
            return;
        }

        room.Otto.ActiveTime += dt;
        room.Otto.Speed = Math.Min(80f + (room.Otto.ActiveTime / 5f) * 10f, 300f);

        var living = room.Players.Where(p => p.IsAlive).ToList();
        if (living.Count == 0) return;
        var centroid = living.Aggregate(Vector2.Zero, (a, p) => a + p.Position) / living.Count;
        var odir = Vector2.Normalize(centroid - room.Otto.Position);
        room.Otto.Position += odir * room.Otto.Speed * dt;
    }

    // ── Bullets ──────────────────────────────────────────────────────────

    private static void UpdateBullets(RoomState room, float dt)
    {
        room.Bullets.RemoveAll(b => b.Life <= 0);
        foreach (var b in room.Bullets)
        {
            b.Position += b.Velocity * dt;
            b.Life     -= dt;
            if (b.Position.X < 0 || b.Position.X > RoomRenderer.LogicalW ||
                b.Position.Y < 0 || b.Position.Y > RoomRenderer.LogicalH)
            { b.Life = 0; continue; }
            if (CollisionHelper.BulletCollidesWithWall(b.Position, room.Maze))
                b.Life = 0;
        }
    }

    // ── Collisions ───────────────────────────────────────────────────────

    private void CheckCollisions(RoomState room)
    {
        // BR-3 bullet vs bullet
        var pb = room.Bullets.Where(b => b.Owner == BulletOwner.Player && b.Life > 0).ToList();
        var rb = room.Bullets.Where(b => b.Owner == BulletOwner.Robot  && b.Life > 0).ToList();
        foreach (var p2 in pb)
        foreach (var r2 in rb)
        {
            if (p2.Life <= 0 || r2.Life <= 0) continue;
            if (Vector2.Distance(p2.Position, r2.Position) < 6f) { p2.Life = 0; r2.Life = 0; }
        }

        // Player bullets vs robots
        foreach (var b in room.Bullets.Where(b => b.Owner == BulletOwner.Player && b.Life > 0))
        foreach (var r in room.Robots.Where(r => r.Alive))
        {
            if (Vector2.Distance(b.Position, r.Position) < 14f)
            {
                r.Alive        = false;
                r.ExplodeTimer = 0.5f;
                b.Life         = 0;
                var shooter = room.Players.FirstOrDefault(p => p.PlayerId == b.ShooterId);
                if (shooter != null) shooter.Score += 50;
            }
        }

        // Robot bullets vs players (skip invincible)
        foreach (var b in room.Bullets.Where(b => b.Owner == BulletOwner.Robot && b.Life > 0))
        foreach (var p in room.Players.Where(p => p.IsAlive && p.InvincibilityTimer <= 0))
        {
            if (Vector2.Distance(b.Position, p.Position) < 12f) { b.Life = 0; KillPlayer(p, room); }
        }

        // Otto vs players (skip invincible)
        if (room.Otto.Active)
        foreach (var p in room.Players.Where(p => p.IsAlive && p.InvincibilityTimer <= 0))
            if (Vector2.Distance(room.Otto.Position, p.Position) < 18f) KillPlayer(p, room);

        // Wall kills (always lethal)
        foreach (var p in room.Players.Where(p => p.IsAlive))
            if (CollisionHelper.CollidesWithWall(p.Position, room.Maze)) KillPlayer(p, room);
    }

    private static void KillPlayer(BerserkPlayer p, RoomState room)
    {
        p.LastDeathPos = p.Position;
        p.Lives--;
        if (p.Lives > 0) p.RespawnTimer = 3f;
    }

    // ── Room clear ───────────────────────────────────────────────────────

    private static void CheckRoomClear(RoomState room)
    {
        if (room.ClearBonusAwarded || !room.Cleared) return;
        room.ClearBonusAwarded = true;
        foreach (var p in room.Players.Where(p => p.IsAlive))
            p.Score += 100 * room.RoomNumber;
    }

    // ── Exits ────────────────────────────────────────────────────────────

    private void CheckExits(RoomState room)
    {
        foreach (var p in room.Players.ToList())
        {
            if (!p.IsAlive || p.InTransition) continue;
            if (!TryGetExit(p.Position, out var side)) continue;
            BeginTransition(p, room, side);
        }
    }

    private static bool TryGetExit(Vector2 pos, out ExitSide side)
    {
        const float GapHalf = MazeGenerator.CELL_W;
        float cx = RoomRenderer.LogicalW / 2f, cy = RoomRenderer.LogicalH / 2f;

        if (pos.Y < 0   && pos.X > cx - GapHalf && pos.X < cx + GapHalf) { side = ExitSide.North; return true; }
        if (pos.Y > RoomRenderer.LogicalH && pos.X > cx - GapHalf && pos.X < cx + GapHalf) { side = ExitSide.South; return true; }
        if (pos.X > RoomRenderer.LogicalW && pos.Y > cy - GapHalf && pos.Y < cy + GapHalf) { side = ExitSide.East;  return true; }
        if (pos.X < 0   && pos.Y > cy - GapHalf && pos.Y < cy + GapHalf) { side = ExitSide.West;  return true; }

        side = default;
        return false;
    }

    private void BeginTransition(BerserkPlayer p, RoomState oldRoom, ExitSide side)
    {
        p.InTransition = true;
        oldRoom.Players.Remove(p);

        var newRoom = _world.GetOrCreate(oldRoom.Id.Neighbor(side));
        p.Position   = SpawnForArrival(side.Opposite());
        p.FadeAlpha  = 1f;
        newRoom.Players.Add(p);

        RecalculatePanels();
        p.InTransition = false;
    }

    private static Vector2 SpawnForArrival(ExitSide arrival) => arrival switch
    {
        ExitSide.North => new Vector2(RoomRenderer.LogicalW / 2f, RoomRenderer.LogicalH - 24f),
        ExitSide.South => new Vector2(RoomRenderer.LogicalW / 2f, 24f),
        ExitSide.East  => new Vector2(24f,                         RoomRenderer.LogicalH / 2f),
        ExitSide.West  => new Vector2(RoomRenderer.LogicalW - 24f, RoomRenderer.LogicalH / 2f),
        _              => new Vector2(RoomRenderer.LogicalW / 2f, RoomRenderer.LogicalH / 2f),
    };

    // ── Helpers ──────────────────────────────────────────────────────────

    private void RecalculatePanels()
    {
        var ids = _world.ActiveRooms.Select(r => r.Id)
            .OrderBy(id => id.Row).ThenBy(id => id.Col).ToList();
        _panelRects = PanelLayout.ComputeRects(ids);
        _panelAnim.SetTarget(_panelRects);
    }

    private static void ClampToRoom(BerserkPlayer p)
    {
        const float pad = 8f;
        p.Position = new Vector2(
            Math.Clamp(p.Position.X, pad, RoomRenderer.LogicalW - pad),
            Math.Clamp(p.Position.Y, pad, RoomRenderer.LogicalH - pad));
    }

    private static int VelocityToDir(Vector2 v)
    {
        float angle = MathF.Atan2(v.Y, v.X);
        int dir = (int)MathF.Round(angle / (MathF.PI / 4f));
        return ((dir % 8) + 8) % 8;
    }

    private static void BounceOffWalls(Robot r)
    {
        const float pad = 12f;
        if (r.Position.X < pad || r.Position.X > RoomRenderer.LogicalW - pad)
            r.Velocity = new Vector2(-r.Velocity.X, r.Velocity.Y);
        if (r.Position.Y < pad || r.Position.Y > RoomRenderer.LogicalH - pad)
            r.Velocity = new Vector2(r.Velocity.X, -r.Velocity.Y);
        r.Position = new Vector2(
            Math.Clamp(r.Position.X, pad, RoomRenderer.LogicalW - pad),
            Math.Clamp(r.Position.Y, pad, RoomRenderer.LogicalH - pad));
    }

    private static Vector2 RandomVelocity(float speed)
    {
        float a = Random.Shared.NextSingle() * MathF.PI * 2f;
        return new Vector2(MathF.Cos(a), MathF.Sin(a)) * speed;
    }

    private static BerserkPlayer? NearestLivingPlayer(Vector2 pos, List<BerserkPlayer> players)
    {
        BerserkPlayer? best = null;
        float bestDist = float.MaxValue;
        foreach (var p in players)
        {
            if (!p.IsAlive) continue;
            float d = Vector2.DistanceSquared(pos, p.Position);
            if (d < bestDist) { bestDist = d; best = p; }
        }
        return best;
    }
}
