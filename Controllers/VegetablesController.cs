using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TarimSulamaProjesiV2.Data;
using TarimSulamaProjesiV2.Models;

namespace TarimSulamaProjesiV2.Controllers
{
    public class VegetablesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VegetablesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Vegetables
        public IActionResult Index()
        {
            var vegetables = _context
                .Vegetables.ToList();
            return View(vegetables);
        }

        // GET: Vegetables/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Vegetables/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Vegetables vegetable)
        {
            if (ModelState.IsValid)
            {
                _context.Vegetables.Add(vegetable);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(vegetable);
        }

        // GET: Vegetables/Details/5
        public IActionResult Details(int id)
        {
            var vegetable = _context.Vegetables.FirstOrDefault(v => v.Id == id);
            if (vegetable == null)
                return NotFound();

            return View(vegetable);
        }

        // GET: Vegetables/Edit/5
        public IActionResult Edit(int id)
        {
            var vegetable = _context.Vegetables.FirstOrDefault(v => v.Id == id);
            if (vegetable == null)
                return NotFound();

            return View(vegetable);
        }

        // POST: Vegetables/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Vegetables vegetable)
        {
            if (id != vegetable.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(vegetable);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(vegetable);
        }

        // GET: Vegetables/Delete/5
        public IActionResult Delete(int id)
        {
            var vegetable = _context.Vegetables.FirstOrDefault(v => v.Id == id);
            if (vegetable == null)
                return NotFound();

            return View(vegetable);
        }

        // POST: Vegetables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var vegetable = _context.Vegetables.FirstOrDefault(v => v.Id == id);
            if (vegetable != null)
            {
                _context.Vegetables.Remove(vegetable);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
