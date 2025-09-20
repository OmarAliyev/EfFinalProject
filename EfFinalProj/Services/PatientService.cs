using EfFinalProj.Context;
using EfFinalProj.Models;
using EfFinalProj.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace EfFinalProj.Services;

public class PatientService : IPatientService
{
    private readonly HospitalDbContext _db;
    public PatientService(HospitalDbContext db) => _db = db;

    public Patient Add(Patient patient)
    {
        _db.Patients.Add(patient);
        _db.SaveChanges();
        return patient;
    }

    public void Update(Patient patient)
    {
        var ex = _db.Patients.Find(patient.Id);
        if (ex == null) return;
        ex.Name = patient.Name;
        ex.Surname = patient.Surname;
        ex.BirthDate = patient.BirthDate;
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var p = _db.Patients.Find(id);
        if (p == null) return;
        _db.Patients.Remove(p);
        _db.SaveChanges();
    }

    public IEnumerable<Patient> GetAll() => _db.Patients.AsNoTracking().ToList();
    public Patient? GetById(int id) => _db.Patients.Find(id);
}