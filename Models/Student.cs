namespace PracticaZR.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    
    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}