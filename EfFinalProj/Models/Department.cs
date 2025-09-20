using System.Numerics;

namespace EfFinalProj.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
