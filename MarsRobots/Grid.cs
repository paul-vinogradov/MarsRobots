namespace MarsRobots
{
    public class Grid
    {
        private readonly int _maxX;
        private readonly int _maxY;
        private readonly HashSet<Position> _scents;

        public Grid(int maxX, int maxY)
        {
            _maxX = maxX;
            _maxY = maxY;
            _scents = new HashSet<Position>();
        }

        public bool IsOutOfBounds(Position position)
        {
            return position.X < 0 || position.X > _maxX ||
                   position.Y < 0 || position.Y > _maxY;
        }

        public bool HasScent(Position position)
        {
            return _scents.Contains(position);
        }

        public void AddScent(Position position)
        {
            _scents.Add(position);
        }
    }
}