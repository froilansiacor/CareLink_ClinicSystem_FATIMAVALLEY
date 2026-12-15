using ClinicSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DoctorsController : Controller
    {
        private readonly ClinicStore _store;

        public DoctorsController(ClinicStore store)
        {
            _store = store;
        }

       
        public IActionResult Index() => View(_store.GetDoctors());

        
    }
}
