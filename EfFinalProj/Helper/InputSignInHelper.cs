namespace EfFinalProj.Helper;

public static class InputSignInHelper
{
    public static (string username, string password) ConsoleInput()
    {
        Console.Write("Enter username: ");
        var username = Console.ReadLine() ?? "";
        Console.Write("Enter password: ");
        var password = Console.ReadLine() ?? "";
        return (username, password);
    }
}