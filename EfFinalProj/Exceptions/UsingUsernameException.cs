namespace EfFinalProj.Exceptions;

public sealed class UsingUsernameException : BaseException
{
    public UsingUsernameException() : base("This Username already using ") { }
}
