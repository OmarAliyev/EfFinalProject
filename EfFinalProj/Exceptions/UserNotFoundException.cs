namespace EfFinalProj.Exceptions;

public sealed class UserNotFoundException : BaseException
{
    public UserNotFoundException(string msg = "User not found") : base(msg) { }
}
