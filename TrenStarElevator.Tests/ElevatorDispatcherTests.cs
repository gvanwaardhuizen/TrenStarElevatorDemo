using Serilog;
using System.Reflection;
using TrenStarElevator.Application.Services;
using TrenStarElevator.Domain.Contracts;
using TrenStarElevator.Domain.Enums;
using TrenStarElevator.Domain.Implementations;
using Xunit;

namespace TrenStarElevator.Tests
{
    public class ElevatorDispatcherTests
    {
        // Create a test logger (writes to console during tests)
        private static readonly ILogger TestLogger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

        private List<IElevator> CreateTestElevator(int count = 3, int capacity = 10)
        {
            var list = new List<IElevator>();
            for (int i = 1; i <= count; i++)
                list.Add(new Elevator(i, 1, capacity));
            return list;
        }

        [Fact]
        public void RequestElevator_AssignsToAnElevator()
        {
            var elevators = CreateTestElevator();
            var dispatcher = new ElevatorDispatcher(elevators, TestLogger);

            dispatcher.RequestElevator(15, Direction.Up, 4);

            bool anyHasStop = elevators.Any(e =>
            {
                var stopsProp = e.GetType().GetProperty("Stops",
                    BindingFlags.Public | BindingFlags.Instance);
                var stops = stopsProp?.GetValue(e) as IReadOnlyCollection<int>;
                return stops != null && stops.Count > 0;
            });

            Assert.True(anyHasStop);
        }

        [Fact]
        public void RequestElevator_DoesNotAssign_WhenElevatorIsFull()
        {
            var elevators = CreateTestElevator(1, capacity: 5);
            var dispatcher = new ElevatorDispatcher(elevators, TestLogger);

            //MAnually fill the elevator
            typeof(Elevator).GetProperty("PassengerCount")!.SetValue(elevators[0], 5);

            dispatcher.RequestElevator(20, Direction.Up, 3);

            var stopsProp = elevators[0].GetType().GetProperty("Stops",
                BindingFlags.Public | BindingFlags.Instance);
            var stops = stopsProp?.GetValue(elevators[0]) as IReadOnlyCollection<int>;

            Assert.NotNull(stops);
            Assert.Empty(stops);
        }

        [Fact]
        public void RequestElevator_PrefersElevatorGoingInSameDirection()
        {
            var elevIdle = new Elevator(1, 1, 10);
            var elevGoingUp = new Elevator(2, 8, 10);

            // Simulate elevGoingUp is moving upwards
            typeof(Elevator).GetProperty("Direction")!.SetValue(elevGoingUp, Direction.Up);

            var dispatcher = new ElevatorDispatcher(new List<IElevator> { elevIdle, elevGoingUp }, TestLogger);

            dispatcher.RequestElevator(15, Direction.Up, 2);

            var stopsProp = elevGoingUp.GetType().GetProperty("Stops",
                BindingFlags.Public | BindingFlags.Instance);
            var stops = stopsProp?.GetValue(elevGoingUp) as IReadOnlyCollection<int>;

            Assert.NotNull(stops);
            Assert.NotEmpty(stops);
        }

        [Fact]
        public void HighSpeedElevator_Implements_IElevator_Correctly()
        {
            IElevator elevator = new HighSpeedElevator(1, 1, 10);
            var dispatcher = new ElevatorDispatcher(new List<IElevator> { elevator }, TestLogger);

            elevator.AddStop(12);
            elevator.MoveOneFloor();

            Assert.True(elevator.CurrentFloor >= 2);
        }
    }
}
