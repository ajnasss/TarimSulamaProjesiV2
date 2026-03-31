using Microsoft.AspNetCore.Mvc;
using TarimSulamaProjesiV2.Models;

namespace TarimSulamaProjesiV2.Controllers
{
    public class MoistureController : Controller
    {
        private readonly Random _random = new Random();

        public IActionResult Index()
        {
            var moisture = new Moisture
            {
                MoistureLevel = _random.Next(0, 101), // 0-100 arası random değer
                ReadingTime = DateTime.Now
            };

            return View(moisture);
        }
    }
}
