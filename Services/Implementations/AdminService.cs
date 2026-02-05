using Microsoft.EntityFrameworkCore;
using StudentPortalSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentPortalSystem.Data;


namespace StudentPortalSystem.Services.Implementations
{
    public class AdminService : IAdminService
    {


        private readonly ApplicationDbContext _context;

        public AdminService(ApplicationDbContext context)
        {
            _context = context;
        }



        //COURSES

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .Include(c => c.CourseSchedules)
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task<Course?> GetCourseByIdAsync(int courseId)
        {
            return await _context.Courses
                .Include(c => c.CourseSchedules)
                .FirstOrDefaultAsync(c => c.CourseId == courseId);
        }


        public async Task CreateCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateCourseAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }


        public async Task DeleteCourseAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) return;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            // schedules auto deleted (cascade)
        }
        
        
        
        // COURSE SCHEDULES

        public async Task<List<CourseSchedule>> GetSchedulesByCourseAsync(int courseId)
        {
            return await _context.CourseSchedules
                .Where(s => s.CourseId == courseId)
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task AddScheduleAsync(CourseSchedule schedule)
        {
            _context.CourseSchedules.Add(schedule);
            await _context.SaveChangesAsync();
        }


        public async Task DeleteScheduleAsync(int scheduleId)
        {
            var schedule = await _context.CourseSchedules.FindAsync(scheduleId);
            if (schedule == null) return;

            _context.CourseSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
        }
    
    }
}