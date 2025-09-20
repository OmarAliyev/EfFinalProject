namespace EfFinalProj.Exceptions;
public sealed class AuthenticationException : BaseException
{
    public AuthenticationException(string msg) : base(msg) { }
}
