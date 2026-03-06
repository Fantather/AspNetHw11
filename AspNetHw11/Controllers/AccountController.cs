using AspNetHw11.Mappers;
using AspNetHw11.Models.Account.InputModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace AspNetHw11.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }


        [HttpGet("login", Name = "LoginPage")]
        public IActionResult Login()
        {
            return View();
        }



        [HttpPost("register")]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterInputModel inputModel)
        {
            if(!ModelState.IsValid)
            {
                return View(inputModel);
            }

            var result = _userManager.CreateAsync(inputModel.ToDomain(), inputModel.Password);
        }
    }
}
