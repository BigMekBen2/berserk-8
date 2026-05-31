using System.Numerics;

namespace Berserk8;

public class Robot
{
    public Vector2 Position;
    public Vector2 Velocity;
    public bool    Alive = true;
    public float   ShootCooldown;
    public float   ExplodeTimer; // > 0 while animating; remove at 0
}
