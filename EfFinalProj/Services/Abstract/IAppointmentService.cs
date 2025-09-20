using EfFinalProj.Models;

namespace EfFinalProj.Services.Abstract;

public interface IAppointmentService
{
    Appointment? Create(int doctorId, int patientId, DateTime date, List<int> slotIds);
    void Cancel(int appointmentId);
    IEnumerable<Appointment> GetAll();
    Appointment? GetById(int id);
}