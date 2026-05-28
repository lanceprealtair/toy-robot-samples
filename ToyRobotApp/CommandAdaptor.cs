namespace ToyRobot;

using System.Text.RegularExpressions;

public class CommandAdaptor
{
    private static string placeCommandPattern = "PLACE (?<x>\\d),(?<y>\\d),(?<direction>NORTH|WEST|EAST|SOUTH)";

    private Simulation simulation;
    private TextWriter output;

    public CommandAdaptor(Simulation simulation, TextWriter output)
    {
        this.simulation = simulation;
        this.output = output;
    }

    public void ProcessCommand(string command)
    {
        command = command.ToUpper().Trim();
        string[] split = command.Split(" ");
        string verb = split[0];

        switch (verb)
        {
            case "PLACE":
                this.Place(command);
                break;
            case "MOVE":
                this.simulation.MoveRobot();
                break;
            case "LEFT":
                this.simulation.TurnRobotLeft();
                break;
            case "RIGHT":
                this.simulation.TurnRobotRight();
                break;
            case "REPORT":
                this.Report();
                break;
            default: // ignore unknown command
                break;
        }
    }

    private void Place(string command)
    {
        var match = Regex.Match(command, placeCommandPattern);
        if (match.Success)
        {
            int x = int.Parse(match.Groups["x"].Value);
            int y = int.Parse(match.Groups["y"].Value);

            var orientation = (Orientation)Enum.Parse(typeof(Orientation), match.Groups["direction"].Value);

            var position = new Position(x, y, orientation);

            this.simulation.PlaceRobot(position);
        }
    }

    private void Report()
    {
        var robot = this.simulation.Robot;
        if (robot != null)
        {
            this.output.WriteLine(robot.ToString());
        }
    }
}
