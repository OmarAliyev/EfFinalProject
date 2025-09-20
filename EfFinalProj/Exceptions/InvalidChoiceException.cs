namespace EfFinalProj.Exceptions;

public sealed class InvalidChoiceException : BaseException
{
    public InvalidChoiceException(string msg = "Wrong Choice") : base(msg) { }
}

