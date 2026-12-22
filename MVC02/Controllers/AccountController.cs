using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC02.Entities.Identity;
using MVC02.MailHelper;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Account;

namespace MVC02.Controllers
{
    public class AccountController : Controller
    {
        public SignInManager<ApplicationUser> _SigninManager { get; }
        public IMailService _MailService { get; }
        public UserManager<ApplicationUser> _UserManager { get; }



        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signinManager,
            IMailService mailService)
        {
            _SigninManager = signinManager;
            _MailService = mailService;
            _UserManager = userManager;
        }

        #region LogIn
        [HttpGet]
        public async Task<IActionResult> Login(CancellationToken ct = default!) => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct = default!)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _UserManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                var result = await _SigninManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

                if (result.Succeeded) return RedirectToAction("Index", "Home");

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("", "Your Account is Locked Out , Try again Later");
                    return View(model);
                }

            }
            ModelState.AddModelError("", "Your Password Or Email Is Not Valid!");
            return View(model);

        }
        #endregion

        #region LogOut

        [HttpPost, ValidateAntiForgeryToken, Authorize]

        public async Task<IActionResult> LogOut(CancellationToken ct = default!)
        {
            await _SigninManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        #endregion


        #region AccessDenied
        [HttpGet]

        public IActionResult AccessDenied() => View();


        #endregion

        #region ForgetPassword
        [HttpGet]
        public IActionResult ForgetPassword() => View();

        [HttpPost, ValidateAntiForgeryToken]

        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model, CancellationToken ct = default!)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _UserManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                //url /action /controller / email+token / requestschema
                var token = await _UserManager.GeneratePasswordResetTokenAsync(user);

                var resetUrl = Url.Action("ResetPassword", "Account",
                    new { email = model.Email, token }, Request.Scheme);

                await _MailService.SendEmailAsync(new MailHelper.Email()
                {
                    To = model.Email,
                    Subject = "Resest Your Password",
                    Body = EmailTemplate.ResetPassword(user.FirstName, resetUrl!)
                }, ct);

            }
            return RedirectToAction(nameof(CheckYourInbox));
        }

        #endregion

        #region CheckYourInbox

        public IActionResult CheckYourInbox() => View();

        #endregion

        #region resetPassword

        [HttpGet]

        public IActionResult ResetPassword(string email, string token)
        {
            if (email is null || token is null) return BadRequest();


            return View(new ResetPasswordViewModel()
            {
                Email = email,
                Token = token
            });


        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model, CancellationToken ct = default!)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _UserManager.FindByEmailAsync(model.Email);

            if (user is null)
            {
                RedirectToAction(nameof(Login));
            }
            else
            {
                var result = await _UserManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
                if (result.Succeeded)
                {

                    TempData["SuccessMessage"] = "-> Password Changed Successfully <- Please Login";
                    RedirectToAction(nameof(Login));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
}

        #endregion

        
    }
}