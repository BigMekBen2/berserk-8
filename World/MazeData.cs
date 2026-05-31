using System.Numerics;
using Raylib_cs;

namespace Berserk8;

public class MazeData
{
    public List<WallSegment> Walls    = new();
    public Rectangle[]       ExitGaps = new Rectangle[4]; // [0]=N [1]=S [2]=E [3]=W
}

public struct WallSegment
{
    public Vector2 Start;
    public Vector2 End;
    public float   Thickness; // always 4f
}
