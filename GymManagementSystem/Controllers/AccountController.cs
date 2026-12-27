using GymManagementSystem.Entities.Identity;
using GymManagementSystem.MailHelpers;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace GymManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signInManager,
                                 IMailService mailService,
                                 IConfiguration configuration,
                                 ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
            _configuration = configuration;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User {UserId} signed in", user.Id);

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        return LocalRedirect(returnUrl);

                    return RedirectToAction("Index", "Home");
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User {UserId} is locked out", user.Id);
                    ModelState.AddModelError("", "Too many failed attempts. Please try again in a few minutes");
                    return View(model);
                }
            }

            ModelState.AddModelError("", "Invalid email or password");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user is not null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var resetLink = BuildResetLink(user.Email!, token);

                    await _mailService.SendEmail(new Email()
                    {
                        To = user.Email!,
                        Subject = "Reset Your Password",
                        Body = EmailTemplates.ResetPassword(user.FirstName, resetLink)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send the reset-password email");
            }

            return RedirectToAction(nameof(CheckYourInbox));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string? email, string? token)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
                return BadRequest();

            return View(new ResetPasswordViewModel() { Email = email, Token = token });
        }

        [AllowAnonymous]
        [HttpPost]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                ModelState.AddModelError(string.Empty, InvalidLinkMessage);
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                await _userManager.ResetAccessFailedCountAsync(user);

                _logger.LogInformation("Password was reset for user {UserId}", user.Id);
                TempData["SuccessMessage"] = "Password changed, Please Log in";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
            {
                var message = error.Code == nameof(IdentityErrorDescriber.InvalidToken)
                    ? InvalidLinkMessage
                    : error.Description;

                ModelState.AddModelError(string.Empty, message);
            }

            return View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private const string InvalidLinkMessage = "This reset link is invalid or has expired. Please request a new one";

        private string BuildResetLink(string email, string token)
        {
            var baseUrl = _configuration["App:PublicBaseUrl"];

            if (!string.IsNullOrWhiteSpace(baseUrl) && Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
            {
                var path = Url.Action("ResetPassword", "Account", new { email, token })!;
                return new Uri(baseUri, path).ToString();
            }

            _logger.LogWarning("App:PublicBaseUrl is not configured, the reset link uses the request host (fine for development only)");
            return Url.ActionLink("ResetPassword", "Account", new { email, token })!;
        }
    }
}
