using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrenStarElevator.Domain.Contracts;
using TrenStarElevator.Domain.Enums;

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
        public Direction Direction { get; private set; } = Direction.IDLE;
        public bool IsMoving => Direction != Direction.IDLE;
        public int PassengerCount { get; private set; }
        public int MaxCapacity { get; } = maxCapacity;

        /// <summary>
        /// Internal collection of floors this elevator needs to stop at.
        /// Made internal to allow unit tests to inspect state.
        /// </summary>
        internal readonly SortedSet<int> Stops = new();

        /// <summary>
        /// Adds a floor stop to the elevator's route.
        /// If the elevator is idle, it sets the initial direction toward the new stop.
        /// </summary>
        /// <param name="floor">The floor number to add as a stop.</param>
        public void AddStop(int floor)
        {
            if (floor == CurrentFloor || Stops.Contains(floor)) 
                return;

            Stops.Add(floor);

            if (Direction == Direction.IDLE)
                Direction = floor > CurrentFloor ? Direction.UP : Direction.DOWN;
        }

        /// <summary>
        /// Moves the elevator one floor toward its next target stop.
        /// Handles arrival at stops, passenger alighting simulation, and direction reversal.
        /// </summary>
        public virtual void MoveOneFloor()
        {
            if (Stops.Count==0)
            {
                Direction = Direction.IDLE;
                return;
            }

            int nextTarget = GetNextTarget();

            // Elevator has arrived at the target floor
            if (CurrentFloor == nextTarget)
            {
                Stops.Remove(CurrentFloor);

                // Simulate some passengers alighting (random for realism in simulation)
                //PassengerCount = Math.Max(0, PassengerCount - new Random().Next(1, 3));

                UpdateDirection();
                return;
            }

            // Move one floor in the correct direction
            Direction = nextTarget > CurrentFloor 
                ? Direction.UP 
                : Direction.DOWN;

            CurrentFloor += Direction == Direction.UP
                ? 1
                : -1;

            // Check if we arrived at a stop after moving
            if (Stops.Contains(CurrentFloor))
            {
                Stops.Remove(CurrentFloor);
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
            if (Stops.Count==0)
                return CurrentFloor;

            if (Direction==Direction.UP)
            {
                var candidates = Stops.Where(f => f>=CurrentFloor);
                return candidates.Any()
                    ? candidates.Min()
                    : Stops.Max();
            }

            var downCandiates = Stops.Where(f => f<=CurrentFloor);
            return downCandiates.Any()
                ? downCandiates.Max()
                : Stops.Max();
        }

        /// <summary>
        /// Updates the elevator's direction after reaching a stop.
        /// Reverses direction only when there are no more stops in the current direction.
        /// </summary>
        private void UpdateDirection()
        {
            if (Stops.Count==0)
            {
                Direction = Direction.IDLE;
                return;
            }

            bool hasAbove = Stops.Any(f => f > CurrentFloor);
            bool hasBelow = Stops.Any(f => f < CurrentFloor);

            if (hasAbove && !hasBelow)
                Direction = Direction.UP;
            else if (hasBelow&& !hasAbove)
                Direction = Direction.DOWN;
            else if (hasAbove && hasBelow && Direction == Direction.IDLE)
                Direction = hasAbove
                    ? Direction.UP
                    : Direction.DOWN;
        }

        /// <summary>
        /// Returns a human-readable status string of the elevator.
        /// </summary>
        public string GetStatus()
        {
            string dir = Direction == Direction.IDLE
                ? "IDLE"
                : Direction.ToString();
            string moving = IsMoving
                ? "MOVING"
                : "STOPPED";
            return $"Elevator #{Id} | Floor: {CurrentFloor} | {dir} | {moving} | Passengers: {PassengerCount}/{MaxCapacity}";
        }
    }
}
