namespace EfFinalProj.Models;

public class TimeSlot
{
    public int Id { get; set; }
    public string Range { get; set; } = null!;
    public bool IsReserved { get; set; }

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public int? AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
}
