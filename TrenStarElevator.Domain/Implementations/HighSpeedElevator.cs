using TrenStarElevator.Domain.Enums;
namespace TrenStarElevator.Domain.Implementations
{
    public class HighSpeedElevator(int id, int initialFloor, int maxCapacity) : Elevator(id, initialFloor, maxCapacity)
    {
        public override void MoveOneFloor()
        {
            base.MoveOneFloor();
            if (Direction != Direction.IDLE && new Random().Next(0, 3) == 0)
                base.MoveOneFloor();
        }
    }
}
