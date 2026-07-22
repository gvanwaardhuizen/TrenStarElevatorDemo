using Serilog;
using TrenStarElevator.Domain.Contracts;
using TrenStarElevator.Domain.Enums;

namespace TrenStarElevator.Application.Services
{
    /// <summary>
    /// Responsible for intelligently assigning elevator requests to the most suitable elevator.
    /// Uses a scoring algorithm to minimize wait times and optimize movement.
    /// </summary>
    public class ElevatorDispatcher
    {
        private readonly IEnumerable<IElevator> _elevators;
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ElevatorDispatcher"/> class.
        /// </summary>
        /// <param name="elevators">Collection of available elevators in the building.</param>
        /// <param name="logger">Serilog logger instance (injected via DI).</param>
        public ElevatorDispatcher(IEnumerable<IElevator> elevators, ILogger logger)
        {
            _elevators = elevators;
            _logger = logger.ForContext<ElevatorDispatcher>();
        }

        /// <summary>
        /// Processes a new elevator call request and assigns the most suitable elevator.
        /// </summary>
        /// <param name="floor">The floor from which the request was made.</param>
        /// <param name="direction">The requested direction (Up or Down).</param>
        /// <param name="passengers">Number of passengers waiting.</param>
        public void RequestElevator(int floor, Direction direction, int passengers)
        {
            if (passengers <= 0)
            {
                _logger.Warning("Invalid elevator request: Passenger count must be greater than zero at floor {Floor}", floor);
                return;
            }

            // Structured logging with properties
            _logger.Information("Elevator requested at floor {Floor} going {Direction} for {Passengers} passengers", floor, direction, passengers);

            IElevator? bestElevator = null;
            int bestScore = int.MaxValue;

            foreach (var elevator in _elevators)
            {
                // Skip elevators that cannot accommodate the passengers
                if (elevator.PassengerCount+ passengers > elevator.MaxCapacity)
                    continue;

                int score = CalculateScore(elevator, floor, direction);

                if (score < bestScore)
                {
                    bestScore = score;
                    bestElevator  = elevator;
                }
            }
            if (bestElevator != null)
            {
                bestElevator.AddStop(floor);

                _logger.Information("Request assigned to Elevator {ElevatorId} | CurrentFloor: {CurrentFloor} | Score: {Score}",
                bestElevator.Id,
                bestElevator.CurrentFloor,
                bestScore);
            }
            else
            {
                _logger.Warning("No suitable elevator available for floor {Floor}. All elevators may be at capacity.", floor);
            }
        }

        /// <summary>
        /// Calculates how suitable an elevator is for a given request.
        /// Lower score = better match.
        /// </summary>
        private int CalculateScore(IElevator elevator, int targetFloor, Direction requestedDirection)
        {
            int distance = Math.Abs(elevator.CurrentFloor - targetFloor);
            int score = distance * 2;

            //Prefer idle elevators
            if (elevator.Direction == Direction.Idle)
                score = distance;

            // Bonus if elevator is moving in the same direction and floor is ahead
            if(elevator.Direction == requestedDirection)
            {
                bool inPath = (requestedDirection == Direction.Up && targetFloor >= elevator.CurrentFloor) ||
                    (requestedDirection == Direction.Down && targetFloor <= elevator.CurrentFloor);

                if (inPath)
                    score -= 5;
            }
            else if (elevator.Direction != Direction.Idle)
            {
                // To avoid direction change
                score += 15;
            }

            // Slight penalty for Loaded elevators
            score += elevator.PassengerCount;

            return Math.Max(0, score);
        }
    }
}
