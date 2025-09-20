using System.Security.Cryptography;

namespace EfFinalProj.Helper;

public static class OtpGenerator
{
    public static string GenerateCode()
    {
        Random rnd = new Random();
        return rnd.Next(100000, 999999).ToString();
    }
}