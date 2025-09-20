using EfFinalProj.Context;
using EfFinalProj.Models;
using EfFinalProj.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace EfFinalProj.Services;

public class AppointmentService : IAppointmentService
{
    private readonly HospitalDbContext _db;
    public AppointmentService(HospitalDbContext db) => _db = db;

    public Appointment? Create(int doctorId, int patientId, DateTime date, List<int> slotIds)
    {
        var doctor = _db.Doctors.Include(d => d.TimeSlots).FirstOrDefault(d => d.Id == doctorId);
        var patient = _db.Patients.Find(patientId);
        if (doctor == null || patient == null) return null;

        var slots = _db.TimeSlots.Where(ts => slotIds.Contains(ts.Id)).ToList();
        if (slots.Any(s => s.IsReserved || s.DoctorId != doctorId)) return null;

        var appointment = new Appointment
        {
            DoctorId = doctorId,
            PatientId = patientId,
            Date = date
        };

        _db.Appointments.Add(appointment);
        _db.SaveChanges(); 

        foreach (var s in slots)
        {
            s.IsReserved = true;
            s.AppointmentId = appointment.Id;
        }

        _db.SaveChanges();
        return appointment;
    }

    public void Cancel(int appointmentId)
    {
        var appointment = _db.Appointments.Include(a => a.TimeSlots).FirstOrDefault(a => a.Id == appointmentId);
        if (appointment == null) return;

        foreach (var ts in appointment.TimeSlots)
        {
            ts.IsReserved = false;
            ts.AppointmentId = null;
        }

        _db.Appointments.Remove(appointment);
        _db.SaveChanges();
    }

    public IEnumerable<Appointment> GetAll() => _db.Appointments.Include(a => a.Doctor).Include(a => a.Patient).Include(a => a.TimeSlots).AsNoTracking().ToList();
    public Appointment? GetById(int id) => _db.Appointments.Include(a => a.TimeSlots).FirstOrDefault(a => a.Id == id);
}