namespace Berserk8;

public class RoomState
{
    public RoomId           Id;
    public MazeData         Maze           = new();
    public List<Robot>      Robots         = new();
    public List<Bullet>     Bullets        = new();
    public List<BerserkPlayer> Players     = new();
    public EvilOtto         Otto           = new();
    public float            OttoTimer      = 18f;
    public int              RoomNumber;
    public bool             ClearBonusAwarded;

    public bool Cleared => Robots.All(r => !r.Alive);
}
