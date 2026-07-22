using System.Reflection;
using TrenStarElevator.Domain.Implementations;
using TrenStarElevator.Domain.Enums;
using Xunit;

namespace TrenStarElevator.Tests
{
    public class ElevatorTests
    {
        private static IReadOnlyCollection<int> GetStops(Elevator elevator)
        {
            return elevator.Stops;
        }
        [Fact]
        public void Constructor_InitializesCorrectly()
        {
            var elevator = new Elevator(1, 5, 12);

            Assert.Equal(1, elevator.Id);
            Assert.Equal(5, elevator.CurrentFloor);
            Assert.Equal(Direction.Idle, elevator.Direction);
            Assert.Equal(0, elevator.PassengerCount);
            Assert.Equal(12, elevator.MaxCapacity);
            Assert.False(elevator.IsMoving);
        }

        [Theory]
        [InlineData(10, Direction.Up)]
        [InlineData(3, Direction.Down)]
        public void AddStop_SetsCorrectDirection_WhenIdle(int targetFloor, Direction expectedDirection)
        {
            var elevator = new Elevator(1, 5, 10);
            elevator.AddStop(targetFloor);

            Assert.Contains(targetFloor, GetStops(elevator));
            Assert.Equal(expectedDirection, elevator.Direction);
        }

        [Fact]
        public void MoveOneFloor_MovesTowardTarget()
        {
            var elevator = new Elevator(1, 5, 10);
            elevator.AddStop(10);

            elevator.MoveOneFloor();

            Assert.Equal(6, elevator.CurrentFloor);
            Assert.Equal(Direction.Up, elevator.Direction);
        }

        [Fact]
        public void MoveOneFloor_ReachesTargetAndRemovesStop()
        {
            var elevator = new Elevator(1, 5, 10);
            elevator.AddStop(6);

            elevator.MoveOneFloor();

            Assert.Equal(6, elevator.CurrentFloor);
            Assert.Empty(GetStops(elevator));
        }

        [Fact]
        public void Elevator_ReversesDirection_AfterReachingEndOfCurrentDirection()
        {
            var elevator = new Elevator(1, 5, 10);
            elevator.AddStop(10);
            elevator.AddStop(2);

            //Move up to floor 10
            for (int i = 0; i < 5; i++)
                elevator.MoveOneFloor();

            Assert.Equal(10, elevator.CurrentFloor);
            Assert.Equal(Direction.Down, elevator.Direction);
        }

        [Fact]
        public void GetStatus_ReturnsExpectedFormat()
        {
            var elevator = new Elevator(3, 1, 10);
            string status = elevator.GetStatus();

            Assert.Contains("Elevator #3", status);
            Assert.Contains("Floor: 1", status);
            Assert.Contains("Idle", status);
            Assert.Contains("STOPPED", status);
        }
    }
}
