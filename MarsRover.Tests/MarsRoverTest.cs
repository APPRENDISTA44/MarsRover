using System.Collections.Generic;
using Xunit;
using MarsRoverApp;

namespace MarsRover.Tests
{
    public class MarsRoverTests
    {
        [Theory]
        [InlineData(0, 0, 'N', "f", 0, 1)]
        [InlineData(0, 0, 'E', "f", 1, 0)]
        [InlineData(1, 1, 'S', "f", 1, 0)]
        [InlineData(1, 1, 'W', "f", 0, 1)]
        public void MoveForward_Simple(int x0, int y0, char dir0, string cmds, int xExp, int yExp)
        {
            var rover = new Rover(x0, y0, dir0, 5, 5);
            var result = rover.Execute(cmds);
            Assert.Equal(xExp, result.X);
            Assert.Equal(yExp, result.Y);
            Assert.False(result.ObstacleDetected);
        }

        [Fact]
        public void TurnLeft_FromNorth_ShouldFaceWest()
        {
            var rover = new Rover(0, 0, 'N', 5, 5);
            var result = rover.Execute("l");
            Assert.Equal('W', result.Direction);
        }

        [Fact]
        public void Wrapping_WrapPastEdge()
        {
            var rover = new Rover(4, 4, 'N', 5, 5); 
            var result = rover.Execute("f");
            Assert.Equal(0, result.Y); // wraps from 4 → 0
        }


        [Fact]
        public void ObstacleDetected_StopsBeforeObstacle()
        {
            var obstacles = new HashSet<(int, int)> { (2, 2) };
            var rover = new Rover(1, 2, 'E', 5, 5, obstacles);
            var result = rover.Execute("f");
            Assert.Equal(1, result.X);
            Assert.Equal(2, result.Y);
            Assert.True(result.ObstacleDetected);
        }

        [Fact]
        public void MultipleCommands_Mixture()
        {
            var obstacles = new HashSet<(int, int)> { (0, 2) };
            var rover = new Rover(0, 0, 'N', 5, 5, obstacles);
            var result = rover.Execute("ffrff");
            Assert.Equal(0, result.X);
            Assert.Equal(1, result.Y);
            Assert.True(result.ObstacleDetected);
        }
    }
}
