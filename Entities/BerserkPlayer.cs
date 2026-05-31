using System.Numerics;
using Raylib_cs;

namespace Berserk8;

public class BerserkPlayer
{
    public int     PlayerId;
    public Color   Color;
    public string  Initials = "";
    public Vector2 Position;
    public Vector2 Velocity;
    public int     FacingDir;           // 0-7, 0=right, CCW
    public float   FadeAlpha = 1f;
    public bool    InTransition;
    public int     Lives = 3;
    public int     Score;
    public float   ShootCooldown;
    public float   RespawnTimer;
    public float   InvincibilityTimer;
    public Vector2 LastDeathPos;

    public bool IsAlive => Lives > 0 && RespawnTimer <= 0f;
}
