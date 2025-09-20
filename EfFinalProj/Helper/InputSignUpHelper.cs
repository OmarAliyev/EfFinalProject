using EfFinalProj.Models;

namespace EfFinalProj.Helper;

public static class InputSignUpHelper
{
    public static (User user, string password) ConsoleInput()
    {
        Console.Write("Enter name : ");
        var name = Console.ReadLine() ?? "";
        Console.Write("Enter surname : ");
        var surname = Console.ReadLine() ?? "";
        Console.Write("Enter email : ");
        var email = Console.ReadLine() ?? "";
        Console.Write("Enter telephone : ");
        var telephone = Console.ReadLine() ?? "";
        Console.Write("Enter username: ");
        var username = Console.ReadLine() ?? "";
        Console.Write("Enter password: ");
        var password = Console.ReadLine() ?? "";

        var user = new User
        {
            Name = name,
            Surname = surname,
            Username = username,
            Email = email,
            Telephone = telephone
        };

        return (user, password);
    }
}