using Microsoft.AspNetCore.Mvc;
using TarimSulamaProjesiV2.Models;

namespace TarimSulamaProjesiV2.Controllers
{
    public class SensorsController : Controller
    {
        private static List<Sensor> _sensors = new List<Sensor>
        {
            new Sensor { Id = 1, Name = "Soil Moisture Sensor", Location = "Field A", Status = "Active" },
            new Sensor { Id = 2, Name = "Temperature Sensor", Location = "Greenhouse B", Status = "Inactive" }
        };

        // GET: Sensors
        public IActionResult Index()
        {
            return View(_sensors);
        }

        // GET: Sensors/Details/5
        public IActionResult Details(int id)
        {
            var sensor = _sensors.FirstOrDefault(s => s.Id == id);
            if (sensor == null)
                return NotFound();

            return View(sensor);
        }

        // GET: Sensors/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Sensors/Create
        [HttpPost]
        public IActionResult Create(Sensor sensor)
        {
            sensor.Id = _sensors.Count + 1;
            _sensors.Add(sensor);
            return RedirectToAction(nameof(Index));
        }

        // GET: Sensors/Edit/5
        public IActionResult Edit(int id)
        {
            var sensor = _sensors.FirstOrDefault(s => s.Id == id);
            if (sensor == null)
                return NotFound();

            return View(sensor);
        }

        // POST: Sensors/Edit/5
        [HttpPost]
        public IActionResult Edit(int id, Sensor updatedSensor)
        {
            var sensor = _sensors.FirstOrDefault(s => s.Id == id);
            if (sensor == null)
                return NotFound();

            sensor.Name = updatedSensor.Name;
            sensor.Location = updatedSensor.Location;
            sensor.Status = updatedSensor.Status;

            return RedirectToAction(nameof(Index));
        }

        // GET: Sensors/Delete/5
        public IActionResult Delete(int id)
        {
            var sensor = _sensors.FirstOrDefault(s => s.Id == id);
            if (sensor == null)
                return NotFound();

            return View(sensor);
        }

        // POST: Sensors/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var sensor = _sensors.FirstOrDefault(s => s.Id == id);
            if (sensor != null)
            {
                _sensors.Remove(sensor);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
