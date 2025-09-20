using EfFinalProj.Context;
using EfFinalProj.Models;
using EfFinalProj.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace EfFinalProj.Services;

public class DoctorService : IDoctorService
{
    private readonly HospitalDbContext _db;
    public DoctorService(HospitalDbContext db) => _db = db;

    public Doctor Add(Doctor doctor)
    {
        _db.Doctors.Add(doctor);
        _db.SaveChanges();
        return doctor;
    }

    public void Update(Doctor doctor)
    {
        var ex = _db.Doctors.Find(doctor.Id);
        if (ex == null) return;
        ex.Name = doctor.Name;
        ex.Surname = doctor.Surname;
        ex.Experience = doctor.Experience;
        ex.DepartmentId = doctor.DepartmentId;
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var d = _db.Doctors.Find(id);
        if (d == null) return;
        _db.Doctors.Remove(d);
        _db.SaveChanges();
    }

    public IEnumerable<Doctor> GetAll() => _db.Doctors.Include(d => d.Department).Include(d => d.TimeSlots).AsNoTracking().ToList();
    public Doctor? GetById(int id) => _db.Doctors.Include(d => d.TimeSlots).FirstOrDefault(d => d.Id == id);
}
