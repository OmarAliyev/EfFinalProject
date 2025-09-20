namespace EfFinalProj.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Telephone { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? ResetCode { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}