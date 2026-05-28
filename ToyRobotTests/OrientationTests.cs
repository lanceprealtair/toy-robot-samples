public class OrientationTests
{
    [Test]
    public void ShouldTurnRightFromNorthToEast()
    {
        Assert.That(Orientation.NORTH.Right(), Is.EqualTo(Orientation.EAST));
    }

    [Test]
    public void ShouldTurnLeftFromNorthToWest()
    {
        Assert.That(Orientation.NORTH.Left(), Is.EqualTo(Orientation.WEST));
    }

    [Test]
    public void ShouldTurnRightFromWestToNorth()
    {
        Assert.That(Orientation.WEST.Right(), Is.EqualTo(Orientation.NORTH));
    }

    [Test]
    public void ShouldTurnLeftFromWestToSouth()
    {
        Assert.That(Orientation.WEST.Left(), Is.EqualTo(Orientation.SOUTH));
    }
}
