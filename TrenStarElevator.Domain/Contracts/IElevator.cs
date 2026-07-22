using TrenStarElevator.Domain.Enums;

namespace TrenStarElevator.Domain.Contracts
{
    public interface IElevator
    {
        int Id { get; }
        int CurrentFloor { get; }
        Direction Direction { get; }
        bool IsMoving { get; }
        int PassengerCount { get; }
        int MaxCapacity { get; }

        string GetStatus();
        void AddStop(int floor);
        void MoveOneFloor();
    }
}
