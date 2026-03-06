using AspNetHw11.Mappers;
using AspNetHw11.Models.Account.InputModels;
using AspNetHw11.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace AspNetHw11.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }


        [HttpGet("login", Name = "LoginPage")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginInputModel inputModel)
        {
            if (!ModelState.IsValid)
            {
                return View(inputModel);
            }

            ApplicationUser? user = await _userManager.FindByEmailAsync(inputModel.Email);
            if(user is null)
            {
                ModelState.AddModelError(string.Empty, "Не верный логин или пароль");
                return View(inputModel);
            }

            var result = await _signInManager
                .PasswordSignInAsync(user.UserName, inputModel.Password, isPersistent: true, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                return RedirectToRoute("TasksIndex");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Аккаунт временно заблокирован");
                return View(inputModel);
            }

            ModelState.AddModelError(string.Empty, "Не верный логин или пароль");
            return View(inputModel);
        }


        [HttpGet("register")]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterInputModel registerModel)
        {
            if(!ModelState.IsValid)
            {
                return View(registerModel);
            }

            ApplicationUser user = registerModel.ToDomain();
            var result = await _userManager.CreateAsync(user, registerModel.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToRoute("TasksIndex");
            }

            foreach(IdentityError error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(registerModel);
        }


        [HttpPost("logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToRoute("TasksIndex");
        }
    }
}
