using System.Numerics;
using Raylib_cs;

namespace Berserk8;

public enum BulletOwner { Player, Robot }

public class Bullet
{
    public Vector2    Position;
    public Vector2    Velocity;
    public Color      Color;
    public float      Life;
    public BulletOwner Owner;
    public int        ShooterId; // PlayerId if Player, else -1
}
