using ClinicWebFinal.DatabaseContext;
using ClinicWebFinal.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace ClinicWebFinal.Controllers
{
    public class AccountController : Controller
    {
        private readonly DigitalTwinPatientDbtestOneContext _db;

        public AccountController(DigitalTwinPatientDbtestOneContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var patient = _db.Patients
                    .FirstOrDefault(p => p.Email == model.Email && p.Password == model.Password);

                if (patient != null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, patient.Id.ToString()),
                        new Claim(ClaimTypes.Role, "Patient"),
                        new Claim(ClaimTypes.Name, patient.Email),
                        new Claim("FullName", $"{patient.Surname} {patient.Name} {patient.Patronymic}"),
                        new Claim("PatientId", patient.Id.ToString())
                    };

                    var claimsIdentuty = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var claimPrincipal = new ClaimsPrincipal(claimsIdentuty);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        claimPrincipal,
                        authProperties);

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Неверный email или пароль");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        [HttpPost]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
