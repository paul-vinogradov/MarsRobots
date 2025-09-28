using NUnit.Framework;
using MarsRobots;

namespace MarsRobots.Tests
{
    [TestFixture]
    public class GridTests
    {
        private Grid _grid;

        [SetUp]
        public void Setup()
        {
            _grid = new Grid(5, 3);
        }

        [TestCase(0, 0, false)]
        [TestCase(5, 3, false)]
        [TestCase(2, 1, false)]
        [TestCase(-1, 0, true)]
        [TestCase(0, -1, true)]
        [TestCase(6, 3, true)]
        [TestCase(5, 4, true)]
        [TestCase(-1, -1, true)]
        [TestCase(10, 10, true)]
        public void IsOutOfBounds_ReturnsCorrectValue(int x, int y, bool expected)
        {            
            var position = new Position(x, y);            
            var result = _grid.IsOutOfBounds(position);
            
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void HasScent_InitiallyReturnsFalse()
        {            
            var position = new Position(2, 1);            
            var hasScent = _grid.HasScent(position);
            
            Assert.That(hasScent, Is.False);
        }

        [Test]
        public void AddScent_DifferentPositions_WorkIndependently()
        {            
            var position1 = new Position(1, 1);
            var position2 = new Position(2, 2);            
            _grid.AddScent(position1);
            
            Assert.That(_grid.HasScent(position1), Is.True);
            Assert.That(_grid.HasScent(position2), Is.False);
        }

        [Test]
        public void AddScent_SamePositionTwice_StillWorks()
        {            
            var position = new Position(4, 1);            
            _grid.AddScent(position);
            _grid.AddScent(position);
            
            Assert.That(_grid.HasScent(position), Is.True);
        }
    }
}