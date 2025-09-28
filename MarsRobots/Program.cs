using System;
using System.IO;

namespace MarsRobots
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                string inputFilePath = "inputs/sampleInput.txt";
                if (!File.Exists(inputFilePath))
                {
                    Console.WriteLine($"Error: file '{inputFilePath}' not found.");
                    return;
                }

                string input = File.ReadAllText(inputFilePath);
                ProcessInput(input);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.ReadKey();
        }

        public static void ProcessInput(string input)
        {
            var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0) return;

            Grid grid = ParseGrid(lines);
            ParseRobots(lines, grid);
        }

        private static Grid ParseGrid(string[] lines)
        {
            var gridDimensions = lines[0].Split(' ');
            var maxX = int.Parse(gridDimensions[0]);
            var maxY = int.Parse(gridDimensions[1]);
            var grid = new Grid(maxX, maxY);
            return grid;
        }
        private static void ParseRobots(string[] lines, Grid grid)
        {
            for (int i = 1; i < lines.Length; i += 2)
            {
                if (i + 1 >= lines.Length) throw new FormatException("Invalid file");

                var robotData = lines[i].Split(' ');
                if (robotData.Length != 3) throw new FormatException("Invalid file");

                var x = int.Parse(robotData[0]);
                var y = int.Parse(robotData[1]);
                var orientation = Enum.Parse<Orientation>(robotData[2]);

                var robot = new Robot(x, y, orientation, grid);

                var instructions = lines[i + 1];
                ExecuteInstructions(robot, instructions, grid);

                Console.WriteLine(robot.ToString());
            }
        }
        public static void ExecuteInstructions(Robot robot, string instructions, Grid grid)
        {
            foreach (char instruction in instructions)
            {
                if (robot.IsLost) break;

                robot.ExecuteCommand(instruction);
            }
        }
    }
}
