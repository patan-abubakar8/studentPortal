using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentPortalSystem.Models;
using StudentPortalSystem.ViewModels.Auth;

namespace StudentPortalSystem.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly UserManager<Student> _userManager;
        private readonly SignInManager<Student> _signInManager;

        public AuthController(
            UserManager<Student> userManager,
            SignInManager<Student> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }




        // LOGIN
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {

                var messages = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => $"• {e.ErrorMessage}");

                return BadRequest(string.Join("\n", messages));

            }
            
 

            //Email input clean
            var email = model.Email.Trim();

            // Find user using email (since login UI is email-based)
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Unauthorized("Invalid email or password");
            
                // Use stored username (which you set as email in Register)
                var result = await _signInManager.PasswordSignInAsync(
                    user.UserName,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: false);
            
            if (!result.Succeeded)
                return Unauthorized("Invalid email or password");

            // Role-based redirect
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return Ok(new
                {
                    redirectUrl = Url.Action("Index", "Admin")
                });
            }

            return Ok(new
            {
                redirectUrl = Url.Action("Index", "Student")
            });
        }




        // REGISTER
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {

                var messages = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => $"• {e.ErrorMessage}");

                return BadRequest(string.Join("\n", messages));

            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
                return BadRequest("Email is already registered.");

            var student = new Student
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
            };

            var result = await _userManager.CreateAsync(student, model.Password);

            if (!result.Succeeded)
            {
                var messages = result.Errors.Select(e => $"• {e.Description}");
                return BadRequest(string.Join("\n", messages));
            }


            // Assign Student role
            await _userManager.AddToRoleAsync(student, "Student");

            // Auto login after registration
            await _signInManager.SignInAsync(student, isPersistent: false);

            return Ok(new
            {
                redirectUrl = Url.Action("Index", "Student")
            });
        }





        // LOGOUT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }



        // ACCESS DENIED
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    

        //FORGET PASSWORD
        /* To-do */
        
        
    }
}