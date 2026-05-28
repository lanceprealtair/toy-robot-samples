[TestFixture]
public class SimulationTests
{
    [Test]
    public void PositionWithNegativeXAxisShouldBeInvalid()
    {
        bool positionValid = FiveByFiveTable().IsPositionValid(new Position(-1, 0, Orientation.NORTH));
        Assert.IsFalse(positionValid);
    }

    [Test]
    public void PositionWithNegativeYAxisShouldBeInvalid()
    {
        bool positionValid = FiveByFiveTable().IsPositionValid(new Position(0, -1, Orientation.NORTH));
        Assert.IsFalse(positionValid);
    }

    [Test]
    public void PositionWithXAxisGreaterThanTableSizeShouldBeInvalid()
    {
        bool positionValid = FiveByFiveTable().IsPositionValid(new Position(5, 0, Orientation.NORTH));
        Assert.IsFalse(positionValid);
    }

    [Test]
    public void FarCornerPositionIsValid()
    {
        bool positionValid = FiveByFiveTable().IsPositionValid(new Position(4, 4, Orientation.NORTH));
        Assert.IsTrue(positionValid);
    }

    [Test]
    public void MiddlePositionIsValid()
    {
        bool positionValid = FiveByFiveTable().IsPositionValid(new Position(2, 2, Orientation.NORTH));
        Assert.IsTrue(positionValid);
    }

    [Test]
    public void PlacingRobotAtInvalidPositionShouldBeIgnored()
    {
        var simulation = FiveByFiveTable();

        simulation.PlaceRobot(InvalidPosition());
        Assert.IsNull(simulation.Robot);
    }

    [Test]
    public void ReplacingRobotWithInvalidPositionShouldIgnoreCommand()
    {
        var simulation = FiveByFiveTable();

        simulation.PlaceRobot(OriginPosition());
        Assert.That(simulation.Robot, Is.EqualTo(OriginPosition()));

        simulation.PlaceRobot(InvalidPosition());
        Assert.That(simulation.Robot, Is.EqualTo(OriginPosition()));
    }

    [Test]
    public void ShouldMoveOneUnitNorth()
    {
        var simulation = FiveByFiveTable();

        simulation.PlaceRobot(OriginPosition());
        simulation.MoveRobot();

        Assert.That(simulation.Robot, Is.EqualTo(new Position(0, 1, Orientation.NORTH)));
    }

    [Test]
    public void ShouldNotMoveNorthBeyondBoundary()
    {
        var simulation = FiveByFiveTable();

        simulation.PlaceRobot(new Position(0, 4, Orientation.NORTH));
        simulation.MoveRobot();

        Assert.That(simulation.Robot, Is.EqualTo(new Position(0, 4, Orientation.NORTH)));
    }

    [Test]
    public void ShouldTurnLeft()
    {
        var simulation = FiveByFiveTable();

        simulation.PlaceRobot(OriginPosition());
        simulation.TurnRobotLeft();

        Assert.That(simulation.Robot, Is.EqualTo(new Position(0, 0, Orientation.WEST)));
    }

    [Test]
    public void ShouldTurnRight()
    {
        var simulation = FiveByFiveTable();

        simulation.PlaceRobot(OriginPosition());
        simulation.TurnRobotRight();

        Assert.That(simulation.Robot, Is.EqualTo(new Position(0, 0, Orientation.EAST)));
    }

    private static Position InvalidPosition()
    {
        return new Position(-1, -1, Orientation.NORTH);
    }

    private static Position OriginPosition()
    {
        return new Position(0, 0, Orientation.NORTH);
    }

    private static Simulation FiveByFiveTable()
    {
        return new Simulation(5, 5);
    }
}
