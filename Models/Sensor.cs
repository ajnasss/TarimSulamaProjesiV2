namespace TarimSulamaProjesiV2.Models
{
    public class Sensor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Status { get; set; } // Active, Inactive
    }
}
