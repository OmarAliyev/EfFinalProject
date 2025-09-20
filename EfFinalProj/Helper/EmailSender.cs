using System.Net;
using System.Net.Mail;

namespace EfFinalProj.Helper;

public static class EmailSender
{
    public static void SendCode(string toEmail, string code)
    {
        var fromEmail = "stepithospital@gmail.com";
        var password = "itzh ourj kton mdtz";

        var client = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(fromEmail, password),
            EnableSsl = true
        };

        var mail = new MailMessage(fromEmail, toEmail)
        {
            Subject = "Password reset code ",
            Body = $"Your code is : {code}"
        };

        client.Send(mail);
    }
    public static void SendEmail(string toEmail)
    {
        string fromEmail = "stepithospital@gmail.com";
        string fromPassword = "itzh ourj kton mdtz";

        MailMessage message = new MailMessage();
        message.From = new MailAddress(fromEmail);
        message.To.Add(toEmail);
        message.Subject = "Hospital Registration";
        message.Body = "Successfully registered to hospital.";

        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
        smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
        smtp.EnableSsl = true;

        smtp.Send(message);
    }
}
