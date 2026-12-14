using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PatientsController : Controller
    {
        private readonly ClinicStore _store;

        public PatientsController(ClinicStore store)
        {
            _store = store;
        }

        // READ (list + search)
        public IActionResult Index(string search)
        {
            ViewData["Search"] = search;
            return View(_store.GetPatients(search));
        }

        // READ (single)
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var patient = _store.GetPatient(id.Value);
            if (patient == null) return NotFound();
            ViewBag.Consultations = _store.GetPatientConsultations(patient.PatientId);
            return View(patient);
        }

        // CREATE
        public IActionResult Create() => View(new Patient { DateOfBirth = DateTime.Today.AddYears(-20) });

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Patient patient)
        {
            if (patient.DateOfBirth > DateTime.Today)
                ModelState.AddModelError(nameof(patient.DateOfBirth), "Date of birth cannot be in the future.");

            if (!ModelState.IsValid) return View(patient);

            _store.AddPatient(patient);
            TempData["Success"] = "Patient added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // UPDATE
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var patient = _store.GetPatient(id.Value);
            if (patient == null) return NotFound();
            return View(patient);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Patient patient)
        {
            if (id != patient.PatientId) return NotFound();

            if (patient.DateOfBirth > DateTime.Today)
                ModelState.AddModelError(nameof(patient.DateOfBirth), "Date of birth cannot be in the future.");

            if (!ModelState.IsValid) return View(patient);

            if (!_store.UpdatePatient(patient)) return NotFound();

            TempData["Success"] = "Patient updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var patient = _store.GetPatient(id.Value);
            if (patient == null) return NotFound();
            ViewBag.ActiveCount = _store.ActiveAppointmentCount(id.Value);
            ViewBag.HistoryCount = _store.HistoryCount(id.Value);
            return View(patient);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (_store.GetPatient(id) == null)
            {
                TempData["Error"] = "That patient no longer exists.";
                return RedirectToAction(nameof(Index));
            }

            // Only ongoing (Pending or Accepted) appointments block the delete.
            // Cancelled, declined and completed ones are history and are removed with the patient.
            var active = _store.ActiveAppointmentCount(id);
            if (active > 0)
            {
                TempData["Error"] = $"Cannot delete this patient: {active} pending or accepted appointment(s) are still open. " +
                                    "Cancel or complete them first.";
                return RedirectToAction(nameof(Index));
            }

            _store.DeletePatient(id);
            TempData["Success"] = "Patient deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
