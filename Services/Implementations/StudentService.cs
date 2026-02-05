using Microsoft.EntityFrameworkCore;
using StudentPortalSystem.Data;
using StudentPortalSystem.Models;


public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _context;

    public StudentService(ApplicationDbContext context)
    {
        _context = context;
    }

    //COURSES 

    public async Task<List<Course>> GetAvailableCoursesAsync(string studentId)
    {
        var enrolledCourseIds = await _context.Enrollments
            .Where(e => e.StudentId == studentId)
            .Select(e => e.CourseId)
            .ToListAsync();

        return await _context.Courses
            .Where(c => !enrolledCourseIds.Contains(c.CourseId))
            .Include(c => c.CourseSchedules)
            .AsNoTracking()
            .ToListAsync();
    }
    
    public async Task<List<Enrollment>> GetEnrollmentsAsync(string studentId)
    {
        return await _context.Enrollments
            .Where(e => e.StudentId == studentId)
            .Include(e => e.Course)
            .Include(e => e.CourseSchedule)
            .AsNoTracking()
            .ToListAsync();
    }
    
    public async Task<List<Course>> GetEnrolledCoursesAsync(string studentId)
    {
        return await _context.Enrollments
            .Where(e => e.StudentId == studentId)
            .Include(e => e.Course)
            .Select(e => e.Course!)
            .Distinct()
            .AsNoTracking()
            .ToListAsync();
    }

    //ENROLLMENT

    public async Task<(bool Success, string Message)> EnrollAsync(
        string studentId,
        int courseId,
        int courseScheduleId)
    {
        bool exists = await _context.Enrollments
            .AnyAsync(e =>
                e.StudentId == studentId &&
                e.CourseId == courseId);

        if (exists)
            return (false, "You are already enrolled in this course.");

        var selectedSchedule = await _context.CourseSchedules
            .FirstOrDefaultAsync(s =>
                s.CourseScheduleId == courseScheduleId &&
                s.CourseId == courseId);

        if (selectedSchedule == null)
            return (false, "Invalid course schedule.");

        var enrolledSchedules = await _context.Enrollments
            .Where(e => e.StudentId == studentId)
            .Include(e => e.CourseSchedule)
            .Select(e => e.CourseSchedule!)
            .ToListAsync();

        if (HasTimeClash(enrolledSchedules, selectedSchedule))
            return (false, "Course timing conflicts with your existing schedule.");

        _context.Enrollments.Add(new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            CourseScheduleId = courseScheduleId
        });

        await _context.SaveChangesAsync();
        return (true, "Enrollment successful.");
    }

    public async Task<(bool Success, string Message)> UnenrollAsync(
        string studentId,
        int enrollmentId)
    {
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e =>
                e.EnrollmentId == enrollmentId &&
                e.StudentId == studentId);

        if (enrollment == null)
            return (false, "Enrollment not found.");

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();

        return (true, "You have successfully unregistered from the course.");
    }

    //HELPER

    private static bool HasTimeClash(
        List<CourseSchedule> existing,
        CourseSchedule incoming)
    {
        foreach (var e in existing)
        {
            if (e.Date != incoming.Date)
                continue;

            if (incoming.StartTime < e.EndTime &&
                e.StartTime < incoming.EndTime)
                return true;
        }
        return false;
    }
}
