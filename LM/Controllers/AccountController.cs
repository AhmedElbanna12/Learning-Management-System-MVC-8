using LM.Models;
using LM.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LM.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<User> userManager,
            SignInManager<User> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // GET Register
        [HttpGet]
        public IActionResult Register() => View();

        // POST Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new User
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                EmailConfirmed = true // ✅ أضف هذا
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Student");
                await _signInManager.SignInAsync(user, false);
                return RedirectToAction("Index", "StudentDashboard");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // GET Login
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                // ✅ للتشخيص فقط - احذفه بعدين
                Console.WriteLine($"User not found: {model.Email}");
                ModelState.AddModelError("", "Invalid login attempt");
                return View(model);
            }

            // ✅ للتشخيص فقط
            Console.WriteLine($"User found: {user.UserName}, Email: {user.Email}");

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName, // ✅ استخدم UserName بدلاً من user
                model.Password,
                false,
                false
            );

            if (result.Succeeded)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Admin"))
                    return RedirectToAction("Index", "AdminDashboard");
                else
                    return RedirectToAction("Index", "StudentDashboard");
            }

            // ✅ للتشخيص
            Console.WriteLine($"Login failed. Locked: {result.IsLockedOut}, NotAllowed: {result.IsNotAllowed}");

            ModelState.AddModelError("", "Invalid login attempt");
            return View(model);
        }

        // Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
