using MarsRobots;
using NUnit.Framework;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace MarsRobots.Tests
{
    [TestFixture]
    public class IntegrationTests //kinda
    {
        private string GetInputFilePath(string filename)
        {
            var baseDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            return Path.Combine(baseDir, "inputs", filename);
        }

        private string GetInputFromFile(string filename)
        {
            var filePath = GetInputFilePath(filename);
            if (!File.Exists(filePath))
            {
                Assert.Ignore($"Test file {filePath} does not exist");
            }
            return File.ReadAllText(filePath);
        }

        private string CaptureConsoleOutput(Action action)
        {
            var originalOut = Console.Out;
            try
            {
                using var stringWriter = new StringWriter();
                Console.SetOut(stringWriter);
                action();
                return stringWriter.ToString();
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }

        [Test]
        public void SampleInput_ProducesExpectedOutput()
        {
            var input = GetInputFromFile("sampleInput.txt");

            var output = CaptureConsoleOutput(() => Program.ProcessInput(input));

            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            Assert.That(lines.Length, Is.EqualTo(3), "Should have 3 robot results");
            Assert.That(lines[0].Trim(), Is.EqualTo("1 1 E"));
            Assert.That(lines[1].Trim(), Is.EqualTo("3 3 N LOST"));
            Assert.That(lines[2].Trim(), Is.EqualTo("2 3 S"));
        }

        [Test]
        public void OutOfBoundsStart_HandlesGracefully()
        {
            var input = GetInputFromFile("outOfBounds.txt");

            Assert.DoesNotThrow(() => Program.ProcessInput(input));
        }


        [TestCase("noGrid.txt")]
        [TestCase("noRobot.txt")]
        [TestCase("noInstructions.txt")]
        public void BustedFile_ThrowsException(string inputFile)
        {
            var input = GetInputFromFile(inputFile);

            Assert.Throws<FormatException>(() => Program.ProcessInput(input));
        }  
    }
}