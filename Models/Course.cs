using System.ComponentModel.DataAnnotations;

namespace StudentPortalSystem.Models;

public class Course 
{
    [Key]
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Course Name is required.")]
    [StringLength(100, MinimumLength = 3)]
    public string CourseName { get; set; } = null!;

    [Required(ErrorMessage = "Course Description is required.")]
    [StringLength(1000, MinimumLength = 10)]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "No of Days is required.")]
    [Range(1, 5, ErrorMessage = "No of Days must be between 1 and 5.")]
    [Display(Name = "No of Days")]
    public int NoOfDays { get; set; }

    // Navigation
    public virtual ICollection<CourseSchedule> CourseSchedules { get; set; } = new List<CourseSchedule>();
    public virtual ICollection<Enrollment>? Enrollments { get; set; }
    
    
}