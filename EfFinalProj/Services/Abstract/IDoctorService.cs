using EfFinalProj.Models;

namespace EfFinalProj.Services.Abstract;

public interface IDoctorService
{
    Doctor Add(Doctor doctor);
    void Update(Doctor doctor);
    void Delete(int id);
    IEnumerable<Doctor> GetAll();
    Doctor? GetById(int id);
}