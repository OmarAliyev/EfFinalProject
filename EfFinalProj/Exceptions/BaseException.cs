namespace EfFinalProj.Exceptions;

public abstract class BaseException : ApplicationException
{
    protected BaseException(string message) : base(message) { }
}

