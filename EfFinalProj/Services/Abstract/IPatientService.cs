using EfFinalProj.Models;

namespace EfFinalProj.Services.Abstract;

public interface IPatientService
{
    Patient Add(Patient patient);
    void Update(Patient patient);
    void Delete(int id);
    IEnumerable<Patient> GetAll();
    Patient? GetById(int id);
}
