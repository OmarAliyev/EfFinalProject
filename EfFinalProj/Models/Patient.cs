namespace EfFinalProj.Models;

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public DateTime BirthDate { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}