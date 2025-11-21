using System.Collections.Generic;
using System.Linq;
using TempoControl.Domain;

namespace TempoControl.DataAccess
{
    public class EmpleadoRepository : Repository<Empleado>
    {
        public EmpleadoRepository(AppDbContext context) : base(context)
        {
        }

        public IEnumerable<Empleado> GetActive()
        {
            return _context.Empleados.Where(e => e.Activo).ToList();
        }
    }
}
