namespace ToyRobot;

public class Simulation
{
    private static int defaultTableSize = 5;

    private int tableSizeX;
    private int tableSizeY;

    public Simulation(int tableSizeX, int tableSizeY)
    {
        this.tableSizeX = tableSizeX;
        this.tableSizeY = tableSizeY;
    }

    public Simulation()
        : this(defaultTableSize, defaultTableSize)
    {
    }

    public Position? Robot { get; private set; }

    public void PlaceRobot(Position position)
    {
        if (this.IsPositionValid(position))
        {
            this.Robot = position;
        }
    }

    public void MoveRobot()
    {
        if (this.Robot != null)
        {
            Position newPosition = InFrontOf(this.Robot);
            if (this.IsPositionValid(newPosition))
            {
                this.Robot = newPosition;
            }
        }
    }

    public void TurnRobotLeft()
    {
        if (this.Robot != null)
        {
            this.Robot = new Position(this.Robot.X, this.Robot.Y, this.Robot.Orientation.Left());
        }
    }

    public void TurnRobotRight()
    {
        if (this.Robot != null)
        {
            this.Robot = new Position(this.Robot.X, this.Robot.Y, this.Robot.Orientation.Right());
        }
    }

    public bool IsPositionValid(Position position)
    {
        return
            position.X >= 0 &&
            position.X < this.tableSizeX &&
            position.Y >= 0 &&
            position.Y < this.tableSizeY;
    }

    private static Position InFrontOf(Position position)
    {
        (int forwardX, int forwardY) = position.Orientation.ForwardMovement();
        int x = position.X + forwardX;
        int y = position.Y + forwardY;
        return new Position(x, y, position.Orientation);
    }
}
