namespace MarsRobots
{
    public record Position(int X, int Y)
    {
        public override string ToString() => $"{X} {Y}"; //records dont need this, but this is for our output
    }
}