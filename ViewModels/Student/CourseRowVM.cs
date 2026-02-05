namespace StudentPortalSystem.ViewModels.Student;

public class CourseRowVM
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
        
    public bool IsSelected { get; set; }
}