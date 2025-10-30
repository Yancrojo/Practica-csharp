namespace PracticaZR.Models;

public class Enrollment
{
    public int Id { get; set; }
    public DateTime EnrollmentDate { get; set; }//
    
    
    public int CourseId { get; set; } //relación de uno
    public Course Course { get; set; }
    
    
    public int StudentId { get; set; }
    public Student Student { get; set; }
    
    
    
}