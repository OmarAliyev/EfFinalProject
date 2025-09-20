namespace EfFinalProj.Exceptions;


public sealed class UsingPhoneException : BaseException
{
    public UsingPhoneException() : base("This phone number already using") { }
}
