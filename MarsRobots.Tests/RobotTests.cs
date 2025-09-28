using NUnit.Framework;
using MarsRobots;

namespace MarsRobots.Tests
{
    [TestFixture]
    public class RobotTests
    {
        // I'm not using Setup because both robot and grid have states that could change between tests

        [Test]
        public void Robot_Constructor_SetsInitialState()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, Orientation.N, grid);
            Assert.That(robot.Position, Is.EqualTo(new Position(2, 1)));
            Assert.That(robot.Orientation, Is.EqualTo(Orientation.N));
            Assert.That(robot.IsLost, Is.False);
        }

        [Test]
        public void Robot_ToString_WithoutLost_ReturnsCorrectFormat()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, Orientation.N, grid);
            Assert.That(robot.ToString(), Is.EqualTo("2 1 N"));
        }

        [Test]
        public void Robot_ToString_WithLost_ReturnsCorrectFormat()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(5, 3, Orientation.N, grid);
            robot.MoveForward();

            Assert.That(robot.ToString(), Is.EqualTo("5 3 N LOST"));
        }

        #region Turn Tests

        [TestCase(Orientation.N, Orientation.W)]
        [TestCase(Orientation.W, Orientation.S)]
        [TestCase(Orientation.S, Orientation.E)]
        [TestCase(Orientation.E, Orientation.N)]
        public void TurnLeft_ChangesOrientationCorrectly(Orientation initial, Orientation expected)
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, initial, grid);
            robot.TurnLeft();

            Assert.That(robot.Orientation, Is.EqualTo(expected));
        }

        [TestCase(Orientation.N, Orientation.E)]
        [TestCase(Orientation.E, Orientation.S)]
        [TestCase(Orientation.S, Orientation.W)]
        [TestCase(Orientation.W, Orientation.N)]
        public void TurnRight_ChangesOrientationCorrectly(Orientation initial, Orientation expected)
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, initial, grid);
            robot.TurnRight();

            Assert.That(robot.Orientation, Is.EqualTo(expected));
        }

        [Test]
        public void Turn_DoesNotChangePosition()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, Orientation.N, grid);
            var initialPosition = robot.Position;
            robot.TurnLeft();
            robot.TurnRight();

            Assert.That(robot.Position, Is.EqualTo(initialPosition));
        }

        #endregion

        #region Movement Tests

        [TestCase(Orientation.N, 2, 2)]
        [TestCase(Orientation.E, 3, 1)]
        [TestCase(Orientation.S, 2, 0)]
        [TestCase(Orientation.W, 1, 1)]
        public void MoveForward_ValidMove_ChangesPositionCorrectly(Orientation orientation, int expectedX, int expectedY)
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, orientation, grid);
            robot.MoveForward();

            Assert.That(robot.Position, Is.EqualTo(new Position(expectedX, expectedY)));
            Assert.That(robot.IsLost, Is.False);
        }

        [Test]
        public void MoveForward_OutOfBounds_MakesRobotLost()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(5, 3, Orientation.N, grid);
            var initialPosition = robot.Position;
            robot.MoveForward();

            Assert.That(robot.Position, Is.EqualTo(initialPosition));
            Assert.That(robot.IsLost, Is.True);
        }

        [Test]
        public void MoveForward_WithScent_DoesNotMoveOrGetLost()
        {
            var grid = new Grid(5, 3);
            var robot1 = new Robot(5, 3, Orientation.N, grid);
            var robot2 = new Robot(5, 3, Orientation.N, grid);
            robot1.MoveForward();
            var initialPosition = robot2.Position;
            robot2.MoveForward();

            Assert.That(robot1.IsLost, Is.True);
            Assert.That(robot2.IsLost, Is.False);
            Assert.That(robot2.Position, Is.EqualTo(initialPosition));
        }

        [Test]
        public void MoveForward_WhenAlreadyLost_DoesNothing()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(5, 3, Orientation.N, grid);
            robot.MoveForward();
            var lostPosition = robot.Position;
            robot.MoveForward();

            Assert.That(robot.Position, Is.EqualTo(lostPosition));
            Assert.That(robot.IsLost, Is.True);
        }

        #endregion

        #region Command Tests

        [TestCase('L')]
        [TestCase('R')]
        [TestCase('F')]
        public void ExecuteCommand_ValidCommands_WorkCorrectly(char command)
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, Orientation.N, grid);
            Assert.DoesNotThrow(() => robot.ExecuteCommand(command));
        }

        [TestCase('W')]
        [TestCase('T')]
        [TestCase('f')] // lowercase
        [TestCase('1')]
        [TestCase(' ')]
        [TestCase('!')]
        public void ExecuteCommand_IgnoresInvalidCommands(char invalidCommand)
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, Orientation.N, grid);
            Assert.DoesNotThrow(() => robot.ExecuteCommand(invalidCommand));
        }

        [Test]
        public void ExecuteCommand_L_TurnsLeft()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, Orientation.N, grid);
            robot.ExecuteCommand('L');

            Assert.That(robot.Orientation, Is.EqualTo(Orientation.W));
        }

        [Test]
        public void ExecuteCommand_R_TurnsRight()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, Orientation.N, grid);
            robot.ExecuteCommand('R');

            Assert.That(robot.Orientation, Is.EqualTo(Orientation.E));
        }

        [Test]
        public void ExecuteCommand_F_MovesForward()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(2, 1, Orientation.N, grid);
            robot.ExecuteCommand('F');

            Assert.That(robot.Position, Is.EqualTo(new Position(2, 2)));
        }

        [Test]
        public void Robot_ComplexSequence_WorksCorrectly()
        {
            var grid = new Grid(5, 3);
            var robot = new Robot(1, 1, Orientation.E, grid);
            var commands = "RFRFRFRF";
            foreach (char command in commands)
            {
                robot.ExecuteCommand(command);
            }

            Assert.That(robot.Position, Is.EqualTo(new Position(1, 1)));
            Assert.That(robot.Orientation, Is.EqualTo(Orientation.E));
            Assert.That(robot.IsLost, Is.False);
        }

        [Test]
        public void Robot_ScentPrevention_WorksCorrectly()
        {
            var grid = new Grid(5, 3);
            var robot1 = new Robot(3, 3, Orientation.N, grid);
            robot1.ExecuteCommand('F'); // 3,3 - out of bounds
            robot1.ExecuteCommand('R');
            robot1.ExecuteCommand('R');
            robot1.ExecuteCommand('F');

            var robot2 = new Robot(3, 3, Orientation.N, grid);
            robot2.ExecuteCommand('F'); // Should be ignored due to scent
            robot2.ExecuteCommand('R');
            robot2.ExecuteCommand('R');
            robot2.ExecuteCommand('F');

            Assert.That(robot1.IsLost, Is.True, "First robot should get lost");
            Assert.That(robot2.IsLost, Is.False, "Second robot should see scent");
        }

        #endregion
    }
}