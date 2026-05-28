Console.WriteLine("Toy Robot Simulator is now ready for commands!");

var toyRobot = new ToyRobot.CommandAdaptor(new ToyRobot.Simulation(), Console.Out);

while (true)
{
    var line = Console.ReadLine();
    if (string.IsNullOrEmpty(line))
    {
        break;
    }

    toyRobot.ProcessCommand(line);
}
