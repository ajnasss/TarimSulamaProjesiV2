using Microsoft.EntityFrameworkCore;
using TarimSulamaProjesiV2.Models;

namespace TarimSulamaProjesiV2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Fruit> Fruits { get; set; }
        public DbSet<Vegetables> Vegetables { get; set; }
        public DbSet<IrrigationSchedule> IrrigationSchedules { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Sensor> Sensors { get; set; }
    }
}
