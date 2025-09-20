namespace EfFinalProj.Exceptions;

public sealed class WrongResetCodeException : BaseException
{
    public WrongResetCodeException(string msg = "Code is wrong") : base(msg) { }
}
