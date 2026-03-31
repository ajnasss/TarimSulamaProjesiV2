using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TarimSulamaProjesiV2.Data;
using TarimSulamaProjesiV2.Models;

namespace TarimSulamaProjesiV2.Controllers
{
    public class FruitsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FruitsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Fruits
        public IActionResult Index()
        {
            var fruits = _context.Fruits.ToList();
            return View(fruits);
        }

        // POST: Fruits/AddFruit
        [HttpPost]
        public IActionResult AddFruit(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var newFruit = new Fruit
                {
                    Name = name,
                    Color = "Belirtilmemiş",
                    WaterRequirement = 1.0
                };
                _context.Fruits.Add(newFruit);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: Fruits/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Fruits/Create
        [HttpPost]
        public IActionResult Create(Fruit fruit)
        {
            if (ModelState.IsValid)
            {
                _context.Fruits.Add(fruit);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(fruit);
        }

        // GET: Fruits/Details/5
        public IActionResult Details(int id)
        {
            var fruit = _context.Fruits.FirstOrDefault(f => f.Id == id);
            if (fruit == null)
                return NotFound();

            return View(fruit);
        }

        // GET: Fruits/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var fruit = _context.Fruits.FirstOrDefault(f => f.Id == id);
            if (fruit == null)
                return NotFound();

            return View(fruit);
        }

        // POST: Fruits/Edit/5
        [HttpPost]
        public IActionResult Edit(int id, Fruit updatedFruit)
        {
            if (id != updatedFruit.Id)
                return NotFound();

            var fruit = _context.Fruits.FirstOrDefault(f => f.Id == id);
            if (fruit == null)
                return NotFound();

            fruit.Name = updatedFruit.Name;
            fruit.Color = updatedFruit.Color;
            fruit.WaterRequirement = updatedFruit.WaterRequirement;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: Fruits/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var fruit = _context.Fruits.FirstOrDefault(f => f.Id == id);
            if (fruit == null)
                return NotFound();

            return View(fruit);
        }

        // POST: Fruits/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var fruit = _context.Fruits.FirstOrDefault(f => f.Id == id);
            if (fruit != null)
            {
                _context.Fruits.Remove(fruit);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
