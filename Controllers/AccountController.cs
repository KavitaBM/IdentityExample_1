using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace IdentityExample_1.Controllers
{
    public class AccountController : Controller
    {
        UserManager<IdentityUser> obj1;
        SignInManager<IdentityUser> obj2;

        public AccountController(UserManager<IdentityUser> obj1, SignInManager<IdentityUser> obj2)
        {
            this.obj1 = obj1;
            this.obj2 = obj2;
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(string email, string password)
        {
            var user = new IdentityUser()
            {
                UserName = email,
                Email = email
            };
            var result = await obj1.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await obj2.SignInAsync(user, false);
                return RedirectToAction("Login");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var result = await obj2.PasswordSignInAsync(email, password, false, false);
            if (result.Succeeded)
            {
                return RedirectToAction("Success");
            }
            ModelState.AddModelError("", "Invalid Login Details");
            return View();
        }
        public IActionResult Success()
        {
            return View();
        }
        public async Task<IActionResult> Logout()
        {
            await obj2.SignOutAsync();
            return RedirectToAction("Login");

        }
    }
}
