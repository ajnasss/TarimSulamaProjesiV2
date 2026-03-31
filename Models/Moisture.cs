
namespace TarimSulamaProjesiV2.Models
{
    public class Moisture
    {
        public int Id { get; set; }
        public int MoistureLevel { get; set; }
        public DateTime ReadingTime { get; set; }
        public bool NeedsWatering => MoistureLevel < 70; // 70% nem eşik değeri
    }
}

