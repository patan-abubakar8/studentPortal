namespace StudentPortalSystem.ViewModels.Admin;

public class CourseScheduleVM
{
    public int CourseId { get; set; }

    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
}
