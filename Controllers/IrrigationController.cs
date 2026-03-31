using Microsoft.AspNetCore.Mvc;
using TarimSulamaProjesiV2.Data;
using TarimSulamaProjesiV2.Models;
using System.Linq;

namespace TarimSulamaProjesiV2.Controllers
{
    public class IrrigationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IrrigationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Irrigation/Index
        public IActionResult Index()
        {
            var schedules = _context.IrrigationSchedules.ToList();
            return View(schedules);
        }

        // GET: Irrigation/History
        public IActionResult History()
        {
            var pastSchedules = _context.IrrigationSchedules
                .Where(s => s.ScheduleTime < DateTime.Now)
                .ToList();

            return View(pastSchedules);
        }

        // GET: Irrigation/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Irrigation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IrrigationSchedule schedule)
        {
            if (ModelState.IsValid)
            {
                _context.IrrigationSchedules.Add(schedule);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Sulama programı başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }

            return View(schedule);
        }

        // GET: Irrigation/Edit/5
        public IActionResult Edit(int id)
        {
            var schedule = _context.IrrigationSchedules.FirstOrDefault(s => s.Id == id);
            if (schedule == null)
            {
                return NotFound();
            }

            return View(schedule);
        }

        // POST: Irrigation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, IrrigationSchedule updatedSchedule)
        {
            if (id != updatedSchedule.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.IrrigationSchedules.Update(updatedSchedule);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Sulama programı başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            return View(updatedSchedule);
        }

        // GET: Irrigation/Delete/5
        public IActionResult Delete(int id)
        {
            var schedule = _context.IrrigationSchedules.FirstOrDefault(s => s.Id == id);
            if (schedule == null)
            {
                return NotFound();
            }

            return View(schedule);
        }

        // POST: Irrigation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var schedule = _context.IrrigationSchedules.FirstOrDefault(s => s.Id == id);
            if (schedule != null)
            {
                _context.IrrigationSchedules.Remove(schedule);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Sulama programı başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Irrigation/Details/5
        public IActionResult Details(int id)
        {
            var schedule = _context.IrrigationSchedules.FirstOrDefault(s => s.Id == id);
            if (schedule == null)
            {
                return NotFound();
            }

            return View(schedule);
        }
    }
}
