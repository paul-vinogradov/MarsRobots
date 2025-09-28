using MarsRobots;
using NUnit.Framework;
using System;

namespace MarsRobots.Tests
{
    [TestFixture]
    public class PositionTests
    {
        [TestCase(0, 0)]
        [TestCase(-5, -10)]
        [TestCase(50, 30)]
        [TestCase(int.MaxValue, int.MinValue)]
        public void Position_HandlesEdgeCases(int x, int y)
        {
            var position = new Position(x, y);

            Assert.That(position.X, Is.EqualTo(x));
            Assert.That(position.Y, Is.EqualTo(y));
            Assert.That(position.ToString(), Is.EqualTo($"{x} {y}"));
        }

        [Test]
        public void Position_Equality_WorksCorrectly()
        {            
            var position1 = new Position(1, 2);
            var position2 = new Position(1, 2);
            var position3 = new Position(2, 1);
            
            Assert.That(position1, Is.EqualTo(position2));
            Assert.That(position1, Is.Not.EqualTo(position3));
        }
    }
}