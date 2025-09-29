using Microsoft.AspNetCore.Mvc;
using HospiTime.Data;
using HospiTime.Models;
using Microsoft.EntityFrameworkCore;

namespace HospiTime.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string doctorName, string specialty)
        {
            var doctors = _context.Doctors.AsQueryable();

            if (!string.IsNullOrEmpty(doctorName))
                doctors = doctors.Where(d => d.Name.Contains(doctorName));

            if (!string.IsNullOrEmpty(specialty))
                doctors = doctors.Where(d => d.Specialty.Contains(specialty));

            ViewBag.Doctors = doctors.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Book(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill all fields.";
                return RedirectToAction("Index");
            }

            if (appointment.Date.DayOfWeek == DayOfWeek.Friday || appointment.Date.DayOfWeek == DayOfWeek.Saturday)
            {
                TempData["Error"] = "Doctors are only available from Sunday to Thursday.";
                return RedirectToAction("Index");
            }

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            TempData["Success"] = "Appointment booked successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult History()
        {
            var appointments = _context.Appointments.Include(a => a.Doctor).ToList();
            return View(appointments);
        }
    }
}