using StudentPortalSystem.Models;

public interface IStudentService
{
    // Courses
    Task<List<Course>> GetAvailableCoursesAsync(string studentId);
    Task<List<Enrollment>> GetEnrollmentsAsync(string studentId);

    // Enrollment
    Task<(bool Success, string Message)> EnrollAsync(
        string studentId,
        int courseId,
        int courseScheduleId
    );

    Task<(bool Success, string Message)> UnenrollAsync(
        string studentId,
        int enrollmentId
    );
}