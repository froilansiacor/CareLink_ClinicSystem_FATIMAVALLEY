using ClinicSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClinicStore _store;

        public HomeController(ClinicStore store)
        {
            _store = store;
        }

        public IActionResult Index()
        {
            
            if (User.IsInRole("Admin"))
            {
                ViewBag.PatientCount = _store.PatientCount;
                ViewBag.DoctorCount = _store.DoctorCount;
                ViewBag.TodayCount = _store.TodayCount;
                ViewBag.PendingCount = _store.PendingCount;
            }
            return View();
        }

        
        public IActionResult About() => User.Identity.IsAuthenticated ? RedirectToAction(nameof(Index)) : View();

        public IActionResult Contact() => User.Identity.IsAuthenticated ? RedirectToAction(nameof(Index)) : View();

        public IActionResult Error() => View();
    }
}
