using EfFinalProj.Context;
using EfFinalProj.Models;

namespace EfFinalProj;

public class DefaultObjects
{
    public static void Objects(HospitalDbContext db)
    {
        if (db.Departments.Any()) return;

        var pedi = new Department { Name = "Pediatriya" };
        var trav = new Department { Name = "Travmatologiya" };
        var stom = new Department { Name = "Stomatologiya" };

        db.Departments.AddRange(pedi, trav, stom);
        db.SaveChanges();

        var d1 = new Doctor { Name = "Leyla", Surname = "Quliyeva", Experience = 4, DepartmentId = pedi.Id };
        var d2 = new Doctor { Name = "Rauf", Surname = "Mehdiyev", Experience = 2, DepartmentId = pedi.Id };
        var d3 = new Doctor { Name = "Nigar", Surname = "Hesenli", Experience = 14, DepartmentId = pedi.Id };

        var d4 = new Doctor { Name = "Samir", Surname = "Qurbanov", Experience = 5, DepartmentId = trav.Id };
        var d5 = new Doctor { Name = "Ayan", Surname = "Rzzayeva", Experience = 4, DepartmentId = trav.Id };

        var d6 = new Doctor { Name = "Elvin", Surname = "Kazimov", Experience = 7, DepartmentId = stom.Id };
        var d7 = new Doctor { Name = "Sabina", Surname = "Memmedli", Experience = 3, DepartmentId = stom.Id };

        db.Doctors.AddRange(d1, d2, d3, d4, d5, d6, d7);
        db.SaveChanges();

        List<string> ranges = new() { "09:00-11:00", "12:00-14:00", "15:00-17:00" };
        var doctors = db.Doctors.ToList();
        foreach (var doc in doctors)
        {
            foreach (var r in ranges)
            {
                db.TimeSlots.Add(new TimeSlot { Range = r, DoctorId = doc.Id, IsReserved = false });
            }
        }

        db.SaveChanges();
    }
}
