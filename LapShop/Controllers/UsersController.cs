
using Microsoft.AspNetCore.Mvc;
using LapShop.Models;
using Microsoft.AspNetCore.Identity;

namespace LapShop.Controllers
{
    public class UsersController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public UsersController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            ModelState.Clear();

            UserModel model = new UserModel();
            model.ReturnUrl = returnUrl;

            return View(model);
        }

        public async Task<IActionResult> LoginOut()
        {
            await _signInManager.SignOutAsync();

            return Redirect("/Users/Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new UserModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserModel model)
        {
            if (!ModelState.IsValid)
                return View("Register", model);

            AppUser user = new AppUser()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email
            };

            try
            {
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

                    if (!roleResult.Succeeded)
                    {
                        foreach (var error in roleResult.Errors)
                            ModelState.AddModelError("", error.Description);

                        return View("Register", model);
                    }

                    var loginResult =
                        await _signInManager.PasswordSignInAsync(user.UserName!,model.Password,true,true);

                    var myUser = await _userManager.FindByEmailAsync(model.Email);

                    await _userManager.AddToRoleAsync(myUser, "Customer");
           

                    if (loginResult.Succeeded)
                        return Redirect("/Users/Login");

                    ModelState.AddModelError("","Account created, but automatic login failed.");
                }
                else
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View("Register", model);
        }

        [HttpPost]
        public async Task<IActionResult> Login(UserModel model, string? returnUrl)
        {
            if (string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError("", "Email and Password are required.");
                return View("Login", model);
            }

            try
            {
                var loginResult = await _signInManager.PasswordSignInAsync(model.Email, model.Password, true, true);

                if (loginResult.Succeeded)
                {
                    if (!string.IsNullOrEmpty(returnUrl) &&
                        Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return Redirect("~/");
                }

                ModelState.AddModelError("", "Email or Password is incorrect.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View("Login", model);
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
        public IActionResult ForgetPassword()
        {
            return View();
        }
    }
}
