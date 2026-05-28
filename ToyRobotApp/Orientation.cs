namespace ToyRobot;

public enum Orientation
{
    NORTH,
    EAST,
    SOUTH,
    WEST,
}

public static class Extentions
{
    public static (int deltaX, int deltaY) ForwardMovement(this Orientation orientation)
    {
        return orientation switch
        {
            Orientation.NORTH => (0, 1),
            Orientation.EAST => (1, 0),
            Orientation.SOUTH => (0, -1),
            Orientation.WEST => (-1, 0),
            _ => throw new ArgumentOutOfRangeException(nameof(orientation)),
        };
    }

    public static Orientation Right(this Orientation orientation)
    {
        var next = (int)orientation + 1;
        return next >= EnumLength() ? Orientation.NORTH : (Orientation)next;
    }

    public static Orientation Left(this Orientation orientation)
    {
        var next = (int)orientation - 1;
        return next < 0 ? Orientation.WEST : (Orientation)next;
    }

    private static int EnumLength()
    {
        return Enum.GetValues(typeof(Orientation)).Length;
    }
}
