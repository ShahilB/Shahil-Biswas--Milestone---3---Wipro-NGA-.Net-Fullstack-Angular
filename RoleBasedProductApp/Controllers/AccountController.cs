using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RoleBasedProductApp.Models;
using System.Threading.Tasks;

namespace RoleBasedProductApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        // Constructor to inject UserManager and SignInManager
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

    // GET: Show the login page
    public IActionResult Login() => View();

        // POST: Handle login form submission with CSRF protection
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            // Find user by username
            var user = await _userManager.FindByNameAsync(username);
            if (user != null)
            {
                // Attempt to sign in
                var result = await _signInManager.PasswordSignInAsync(user.UserName, password, true, false);
                if (result.Succeeded)
                    return RedirectToAction("Index", "Product");
            }
            // If login fails, show error
            ViewBag.Error = "Invalid login attempt";
            return View();
        }

        // Log out the current user
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

    }
}