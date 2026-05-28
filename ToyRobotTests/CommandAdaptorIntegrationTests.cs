namespace ToyRobotTests;

public class CommandAdaptorIntegrationTests
{
    [Test]
    public void ShouldRunExampleA()
    {
        this.RunAndCompareOutput(
            "PLACE 0,0,NORTH" + Environment.NewLine +
            "MOVE" + Environment.NewLine +
            "REPORT",
            "0,1,NORTH" + Environment.NewLine);
    }

    [Test]
    public void ShouldRunExampleB()
    {
        this.RunAndCompareOutput(
            "PLACE 0,0,NORTH" + Environment.NewLine +
            "LEFT" + Environment.NewLine +
            "REPORT",
            "0,0,WEST" + Environment.NewLine);
    }

    [Test]
    public void ShouldRunExampleC()
    {
        this.RunAndCompareOutput(
            "PLACE 1,2,EAST" + Environment.NewLine +
            "MOVE" + Environment.NewLine +
            "MOVE" + Environment.NewLine +
            "LEFT" + Environment.NewLine +
            "MOVE" + Environment.NewLine +
            "REPORT",
            "3,3,NORTH" + Environment.NewLine);
    }

    public void RunAndCompareOutput(string input, string expectedOutput)
    {
        using (TextWriter output = new StringWriter())
        using (var inputReader = new StringReader(input))
        {
            var commandAdaptor = new CommandAdaptor(new Simulation(), output);

            while (true)
            {
                var line = inputReader.ReadLine();
                if (string.IsNullOrEmpty(line))
                {
                    break;
                }

                commandAdaptor.ProcessCommand(line);
            }

            Assert.That(output.ToString(), Is.EqualTo(expectedOutput));
        }
    }
}
