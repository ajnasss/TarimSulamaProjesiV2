namespace TarimSulamaProjesiV2.Models
{
    public class IrrigationSchedule
    {
        public int Id { get; set; }
        public string ItemType { get; set; } = string.Empty; // Fruit or Vegetable
        public DateTime ScheduleTime { get; set; } // DateTime format for scheduling
        public double Duration { get; set; } // Duration in minutes
    }
}
