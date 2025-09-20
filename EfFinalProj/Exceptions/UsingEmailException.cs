namespace EfFinalProj.Exceptions;

public sealed class UsingEmailException : BaseException
{
    public UsingEmailException() : base("This email already using  ") { }
}
