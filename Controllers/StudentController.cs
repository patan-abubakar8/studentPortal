using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentPortalSystem.Models;
using StudentPortalSystem.Services;
using StudentPortalSystem.ViewModels.Student;

namespace StudentPortalSystem.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly UserManager<Student> _userManager;

        public StudentController(
            IStudentService studentService,
            UserManager<Student> userManager)
        {
            _studentService = studentService;
            _userManager = userManager;
        }

        // ================= DASHBOARD =================

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        
        // ================= ALL COURSES TAB =================

        [HttpGet]
        public async Task<IActionResult> AllCourses()
        {
            var studentId = _userManager.GetUserId(User);
            if (studentId == null)
                return Unauthorized();

            var courses = await _studentService.GetAvailableCoursesAsync(studentId);

            var vm = courses.Select(c => new CourseRowVM
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                Description = c.Description,
                IsSelected = false
            }).ToList();

            return PartialView("_AllCourses", vm);
        }

        // ================= SELECTED COURSES TAB =================

        [HttpGet]
        public async Task<IActionResult> SelectedCourses()
        {
            var studentId = _userManager.GetUserId(User);
            if (studentId == null)
                return Unauthorized();

            var enrollments = await _studentService.GetEnrollmentsAsync(studentId);

            var vm = enrollments.Select(e => new CourseRowVM
            {
                CourseId = e.CourseId,
                CourseName = e.Course!.CourseName,
                Description = e.Course.Description,
                IsSelected = true
            }).ToList();

            return PartialView("_SelectedCourses", vm);
        }

        // ================= ENROLL =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId, int courseScheduleId)
        {
            var studentId = _userManager.GetUserId(User);
            if (studentId == null)
                return Unauthorized();

            var result = await _studentService
                .EnrollAsync(studentId, courseId, courseScheduleId);

            return Json(new
            {
                success = result.Success,
                message = result.Message
            });
        }

        // ================= UNENROLL =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unenroll(int enrollmentId)
        {
            var studentId = _userManager.GetUserId(User);
            if (studentId == null)
                return Unauthorized();

            var result = await _studentService
                .UnenrollAsync(studentId, enrollmentId);

            return Json(new
            {
                success = result.Success,
                message = result.Message
            });
        }

        
        
        // ================= AJAX HELPERS =================

        
        [HttpGet]
        public async Task<IActionResult> GetCourseSchedules(int courseId)
        {
            var schedules = await _studentService
                .GetAvailableCoursesAsync(_userManager.GetUserId(User)!);

            var course = schedules.FirstOrDefault(c => c.CourseId == courseId);
            if (course == null)
                return NotFound();

            var result = course.CourseSchedules
                .OrderBy(s => s.Date)
                .ThenBy(s => s.StartTime)
                .Select(s => new
                {
                    id = s.CourseScheduleId,
                    text = $"{s.Date:dd/MM/yyyy} | {s.StartTime:hh\\:mm} - {s.EndTime:hh\\:mm}"
                });

            return Json(result);
        }

        
        [HttpGet]
        public async Task<IActionResult> ViewEnrollment(int courseId)
        {
            var studentId = _userManager.GetUserId(User);
            if (studentId == null)
                return Unauthorized();

            var enrollments = await _studentService.GetEnrollmentsAsync(studentId);

            var enrollment = enrollments.FirstOrDefault(e => e.CourseId == courseId);
            if (enrollment == null)
                return NotFound();

            return Json(new
            {
                courseName = enrollment.Course!.CourseName,
                description = enrollment.Course.Description,
                date = enrollment.CourseSchedule!.Date.ToString("dd/MM/yyyy"),
                startTime = enrollment.CourseSchedule.StartTime.ToString("hh\\:mm"),
                endTime = enrollment.CourseSchedule.EndTime.ToString("hh\\:mm")
            });
        }
        
    }
}
