using System;

namespace MarsRobots
{
    public class Robot
    {
        public Position Position { get; private set; }
        public Orientation Orientation { get; private set; }
        public bool IsLost { get; private set; }

        private Grid _grid;

        // Direction vectors
        private readonly int[] _deltaX = [0, 1, 0, -1];
        private readonly int[] _deltaY = { 1, 0, -1, 0 };

        public Robot(int x, int y, Orientation orientation, Grid grid)
        {
            Position = new Position(x, y);
            Orientation = orientation;
            IsLost = false;
            _grid = grid;
        }

        public void TurnLeft()
        {
            Orientation = (Orientation)(((int)Orientation + 3) % 4);
        }
        public void TurnRight()
        {
            Orientation = (Orientation)(((int)Orientation + 1) % 4);
        }
        public void MoveForward()
        {
            if (IsLost) return;

            Position newPosition = new Position(
                Position.X + _deltaX[(int)Orientation],
                Position.Y + _deltaY[(int)Orientation]
            );

            if (_grid.IsOutOfBounds(newPosition))
            {
                if (_grid.HasScent(Position)) return;

                _grid.AddScent(Position);
                IsLost = true;
                return;
            }
            Position = newPosition;
        }
        public void ExecuteCommand(char command)
        {
            switch (command)
            {
                case 'L':
                    TurnLeft();
                    break;
                case 'R':
                    TurnRight();
                    break;
                case 'F':
                    MoveForward();
                    break;
                default:
                    //ignore invalid
                    break;
            }
        }
        public override string ToString()
        {
            string result = $"{Position} {Orientation}";
            if (IsLost)
                result += " LOST";
            return result;
        }
    }
}