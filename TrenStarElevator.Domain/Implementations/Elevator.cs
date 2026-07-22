using TrenStarElevator.Domain.Contracts;
using TrenStarElevator.Domain.Enums;
using System.Collections.Generic;


namespace TrenStarElevator.Domain.Implementations
{
    /// <summary>
    /// Represents a standard passenger elevator in the building.
    /// Handles movement, stop management, direction changes, and basic passenger capacity.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="Elevator"/> class.
    /// </remarks>
    /// <param name="id">Unique identifier for the elevator.</param>
    /// <param name="initialFloor">Starting floor of the elevator.</param>
    /// <param name="maxCapacity">Maximum number of passengers the elevator can carry.</param>
    public class Elevator(int id, int initialFloor, int maxCapacity) : IElevator
    {
        public int Id { get; } = id;
        public int CurrentFloor { get; private set; } = initialFloor;
        public Direction Direction { get; private set; } = Direction.Idle;
        public bool IsMoving => Direction != Direction.Idle;
        public int PassengerCount { get; private set; }
        public int MaxCapacity { get; } = maxCapacity;

        // Private mutable collection (used internally for Add/Remove)
        private readonly SortedSet<int> _stops = new();

        /// <summary>
        /// Exposes the stops as read-only for testing and external inspection.
        /// </summary>
        public IReadOnlyCollection<int> Stops => _stops;

        /// <summary>
        /// Adds a floor stop to the elevator's route.
        /// If the elevator is idle, it sets the initial direction toward the new stop.
        /// </summary>
        /// <param name="floor">The floor number to add as a stop.</param>
        public void AddStop(int floor)
        {
            if (floor == CurrentFloor || Stops.Contains(floor)) 
                return;

            _stops.Add(floor);

            if (Direction == Direction.Idle)
                Direction = floor > CurrentFloor ? Direction.Up : Direction.Down;
        }

        /// <summary>
        /// Moves the elevator one floor toward its next target stop.
        /// Handles arrival at stops, passenger alighting simulation, and direction reversal.
        /// </summary>
        public virtual void MoveOneFloor()
        {
            if (Stops.Count==0)
            {
                Direction = Direction.Idle;
                return;
            }

            int nextTarget = GetNextTarget();

            // Elevator has arrived at the target floor
            if (CurrentFloor == nextTarget)
            {
                _stops.Remove(CurrentFloor);
                PassengerCount = Math.Max(0, PassengerCount - new Random().Next(1, 3));
                UpdateDirection();
                return;
            }

            // Move one floor in the correct direction
            Direction = nextTarget > CurrentFloor 
                ? Direction.Up 
                : Direction.Down;
            CurrentFloor += Direction == Direction.Up
                ? 1
                : -1;

            // Check if we arrived at a stop after moving
            if (Stops.Contains(CurrentFloor))
            {
                _stops.Remove(CurrentFloor);
                PassengerCount=Math.Max(0, PassengerCount - new Random().Next(1, 3));
                UpdateDirection();
            }
        }

        /// <summary>
        /// Determines the next floor the elevator should move toward based on current direction.
        /// Implements a basic SCAN-like behavior.
        /// </summary>
        private int GetNextTarget()
        {
            if (_stops.Count==0)
                return CurrentFloor;

            if (Direction==Direction.Up)
            {
                var candidates = _stops.Where(f => f>=CurrentFloor);
                return candidates.Any()
                    ? candidates.Min()
                    : Stops.Max();
            }

            var downCandiates = _stops.Where(f => f<=CurrentFloor);
            return downCandiates.Any()
                ? downCandiates.Max()
                : _stops.Max();
        }

        /// <summary>
        /// Updates the elevator's direction after reaching a stop.
        /// Reverses direction only when there are no more stops in the current direction.
        /// </summary>
        private void UpdateDirection()
        {
            if (_stops.Count == 0)
            {
                Direction = Direction.Idle;
                return;
            }

            bool hasAbove = _stops.Any(f => f > CurrentFloor);
            bool hasBelow = _stops.Any(f => f < CurrentFloor);

            if (hasAbove && !hasBelow)
                Direction = Direction.Up;
            else if (hasBelow&& !hasAbove)
                Direction = Direction.Down;
            else if (hasAbove && hasBelow && Direction == Direction.Idle)
                Direction = hasAbove
                    ? Direction.Up
                    : Direction.Down;
        }

        /// <summary>
        /// Returns a human-readable status string of the elevator.
        /// </summary>
        public string GetStatus()
        {
            string dirText = Direction switch
            {
                Direction.Idle => "Idle",
                Direction.Up => "Up",
                Direction.Down => "Down",
                _ => Direction.ToString()
            };

            string movingText = IsMoving 
                ? "MOVING" 
                : "STOPPED";
            return $"Elevator #{Id} | Floor: {CurrentFloor} | {dirText} | {movingText} | Passengers: {PassengerCount}/{MaxCapacity}";
        }
    }
}
