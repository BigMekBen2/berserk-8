namespace Berserk8;

public readonly record struct RoomId(int Col, int Row)
{
    public RoomId North => new(Col,     Row - 1);
    public RoomId South => new(Col,     Row + 1);
    public RoomId East  => new(Col + 1, Row    );
    public RoomId West  => new(Col - 1, Row    );

    public RoomId Neighbor(ExitSide side) => side switch
    {
        ExitSide.North => North,
        ExitSide.South => South,
        ExitSide.East  => East,
        ExitSide.West  => West,
        _ => throw new ArgumentOutOfRangeException()
    };

    public ExitSide Opposite() => throw new NotSupportedException("Call ExitSideExtensions.Opposite()");
}

public enum ExitSide { North, South, East, West }

public static class ExitSideExtensions
{
    public static ExitSide Opposite(this ExitSide side) => side switch
    {
        ExitSide.North => ExitSide.South,
        ExitSide.South => ExitSide.North,
        ExitSide.East  => ExitSide.West,
        ExitSide.West  => ExitSide.East,
        _ => throw new ArgumentOutOfRangeException()
    };
}
