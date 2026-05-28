namespace ToyRobot;

public class Position
{
    public Position(int x, int y, Orientation orientation)
    {
        this.X = x;
        this.Y = y;
        this.Orientation = orientation;
    }

    public int X { get; }

    public int Y { get; }

    public Orientation Orientation { get; }

    public override bool Equals(object? obj) => this.Equals(obj as Position);

    public bool Equals(Position? position)
    {
        if (position is null)
        {
            return false;
        }

        // Optimization for a common success case.
        if (object.ReferenceEquals(this, position))
        {
            return true;
        }

        // If run-time types are not exactly the same, return false.
        if (this.GetType() != position.GetType())
        {
            return false;
        }

        // Return true if the fields match.
        // Note that the base class is not invoked because it is
        // System.Object, which defines Equals as reference equality.
        return (this.X == position.X) && (this.Y == position.Y) && (this.Orientation == position.Orientation);
    }

    public override int GetHashCode() => (this.X, this.Y, this.Orientation).GetHashCode();

    public override string ToString()
    {
        return $"{this.X},{this.Y},{this.Orientation}";
    }
}
