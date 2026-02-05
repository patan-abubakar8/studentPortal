using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPortalSystem.Services;
using StudentPortalSystem.Models;
using StudentPortalSystem.ViewModels.Admin;

namespace StudentPortalSystem.Controllers;
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _adminService.GetAllCoursesAsync();
        return View(courses);
    }

    [HttpGet]
    public IActionResult CreateCourse()
    {
        return View("Create");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCourse(Course model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _adminService.CreateCourseAsync(model);
        return Json(new { success = true, courseId = model.CourseId });
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCourse(int courseId)
    {
        await _adminService.DeleteCourseAsync(courseId);
        return Ok();
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSchedule(CourseScheduleVM vm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        if (TimeOnly.Parse(vm.EndTime) <= TimeOnly.Parse(vm.StartTime))
            return BadRequest("End time must be greater than start time");

        
        var schedule = new CourseSchedule
        {
            CourseId = vm.CourseId,
            Date = DateOnly.Parse(vm.Date),
            StartTime = TimeOnly.Parse(vm.StartTime),
            EndTime = TimeOnly.Parse(vm.EndTime)
        };

        await _adminService.AddScheduleAsync(schedule);
        return Ok();
    }
    
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _adminService.GetCourseByIdAsync(id);
        if (course == null)
            return NotFound();

        return View("Create", course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCourse(Course model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _adminService.UpdateCourseAsync(model);
        return Ok(new { success = true });
    }


}