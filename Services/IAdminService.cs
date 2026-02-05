using StudentPortalSystem.Models;

namespace StudentPortalSystem.Services;

public interface IAdminService
{
    // Courses
    Task<List<Course>> GetAllCoursesAsync();
    Task<Course?> GetCourseByIdAsync(int courseId);
    Task CreateCourseAsync(Course course);
    Task UpdateCourseAsync(Course course);
    Task DeleteCourseAsync(int courseId);

    // Course Schedules
    Task<List<CourseSchedule>> GetSchedulesByCourseAsync(int courseId);
    Task AddScheduleAsync(CourseSchedule schedule);
    Task DeleteScheduleAsync(int scheduleId);
}