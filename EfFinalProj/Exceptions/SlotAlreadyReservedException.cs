namespace EfFinalProj.Exceptions;

public sealed class SlotAlreadyReservedException : BaseException
{
    public SlotAlreadyReservedException() : base("This slot is already reserved") { }
}