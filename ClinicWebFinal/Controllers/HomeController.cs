using ClinicWebFinal.DatabaseContext;
using ClinicWebFinal.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ClinicWebFinal.Controllers
{
    [Authorize(Roles = "Patient")]

    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DigitalTwinPatientDbtestOneContext _db;

        public HomeController(ILogger<HomeController> logger, DigitalTwinPatientDbtestOneContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var patientIdClaim = User.FindFirst("PatientId")?.Value;
            if (int.TryParse(patientIdClaim, out var patientId))
            {
                var patient = _db.Patients
                    .FirstOrDefault(p => p.Id == patientId);

                if (patient != null)
                {
                    ViewBag.PatientFullName = $"{patient.Surname} {patient.Name} {patient.Patronymic}";
                }
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
