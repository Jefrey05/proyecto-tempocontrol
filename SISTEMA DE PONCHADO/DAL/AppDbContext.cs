using Microsoft.EntityFrameworkCore;
using TempoControl.Domain;

namespace TempoControl.DataAccess
{
    // Contexto de EF Core (Puente con la BD)
    public class AppDbContext : DbContext
    {
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<RegistroFichaje> Fichajes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configuración SQLite
            optionsBuilder.UseSqlite("Data Source=tempocontrol.db");
        }
    }
}
