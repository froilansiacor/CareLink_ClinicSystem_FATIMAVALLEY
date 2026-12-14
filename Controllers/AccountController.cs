using System.Security.Claims;
using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ClinicStore _store;
        private readonly IConfiguration _config;

        public AccountController(ClinicStore store, IConfiguration config)
        {
            _store = store;
            _config = config;
        }

        // Step 1: choose Patient, Doctor or Admin
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated) return RedirectToHome();
            return View();
        }

        // Step 2: sign-in form for the chosen role
        [HttpGet]
        public IActionResult SignIn(string role, string returnUrl = null)
        {
            if (!IsValidRole(role)) return RedirectToAction(nameof(Login));

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { Role = role });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(LoginViewModel model, string returnUrl = null)
        {
            if (!IsValidRole(model.Role)) return RedirectToAction(nameof(Login));
            if (!ModelState.IsValid) return View(model);

            var user = _store.ValidateUser(model.Username, model.Password, model.Role);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty,
                    $"Invalid username or password for a {model.Role.ToLower()} account.");
                return View(model);
            }

            await SignInAsync(user);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToHome(user.Role);
        }

        // New patients create their own account
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated) return RedirectToHome();
            return View(new RegisterViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.DateOfBirth.HasValue && model.DateOfBirth.Value.Date > DateTime.Today)
                ModelState.AddModelError(nameof(model.DateOfBirth), "Date of birth cannot be in the future.");

            if (!string.IsNullOrWhiteSpace(model.Username) && _store.UsernameExists(model.Username.Trim()))
                ModelState.AddModelError(nameof(model.Username), "That username is already taken.");

            if (!ModelState.IsValid) return View(model);

            var user = _store.RegisterPatient(model);
            await SignInAsync(user);

            TempData["Success"] = "Welcome to CareLink! Your account is ready. You can book your first appointment now.";
            return RedirectToAction("Index", "Portal");
        }

        // New doctors create their own account. The clinic gives them an access code, so
        // that not just anybody can make a Doctor login. Change the code in appsettings.json
        // ("DoctorRegistrationCode"); the default is CARELINK-DOCTOR.
        [HttpGet]
        public IActionResult RegisterDoctor()
        {
            if (User.Identity.IsAuthenticated) return RedirectToHome();
            return View(new DoctorRegisterViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterDoctor(DoctorRegisterViewModel model)
        {
            var expected = _config["DoctorRegistrationCode"];
            if (string.IsNullOrWhiteSpace(expected)) expected = "CARELINK-DOCTOR";

            if (!string.IsNullOrEmpty(model.AccessCode) && model.AccessCode.Trim() != expected)
                ModelState.AddModelError(nameof(model.AccessCode), "That access code is not correct. Ask the clinic administrator.");

            if (!string.IsNullOrWhiteSpace(model.Username) && _store.UsernameExists(model.Username.Trim()))
                ModelState.AddModelError(nameof(model.Username), "That username is already taken.");

            if (!ModelState.IsValid)
            {
                model.Password = model.ConfirmPassword = model.AccessCode = "";
                return View(model);
            }

            var user = _store.RegisterDoctor(model);
            await SignInAsync(user);

            TempData["Success"] = "Welcome to CareLink, " + user.FullName + "! Your doctor account is ready.";
            return RedirectToAction("Index", "DoctorPortal");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccessDenied() => View();

        // ---- helpers ----

        private async Task SignInAsync(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim("FullName", user.FullName),
                new Claim(ClaimTypes.Role, user.Role)
            };
            if (user.PatientId.HasValue)
                claims.Add(new Claim("PatientId", user.PatientId.Value.ToString()));
            if (user.DoctorId.HasValue)
                claims.Add(new Claim("DoctorId", user.DoctorId.Value.ToString()));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
        }

        private static bool IsValidRole(string role) => role == "Admin" || role == "Doctor" || role == "Patient";

        private IActionResult RedirectToHome(string role = null)
        {
            role ??= User.IsInRole("Admin") ? "Admin" : User.IsInRole("Doctor") ? "Doctor" : "Patient";
            return role switch
            {
                "Admin" => RedirectToAction("Index", "Home"),
                "Doctor" => RedirectToAction("Index", "DoctorPortal"),
                _ => RedirectToAction("Index", "Portal")
            };
        }
    }
}
