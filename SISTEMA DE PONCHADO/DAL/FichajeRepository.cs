using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TempoControl.Domain;

namespace TempoControl.DataAccess
{
    public class FichajeRepository : Repository<RegistroFichaje>
    {
        public FichajeRepository(AppDbContext context) : base(context)
        {
        }

        public RegistroFichaje? GetLastFichajeForEmployee(int empleadoId)
        {
            return _context.Fichajes
                .Where(f => f.EmpleadoId == empleadoId)
                .OrderByDescending(f => f.FechaHoraEntrada)
                .FirstOrDefault();
        }

        public IEnumerable<RegistroFichaje> GetByMonth(int month, int year)
        {
            return _context.Fichajes
                .Include(f => f.Empleado)
                .Where(f => f.FechaHoraEntrada.Month == month && f.FechaHoraEntrada.Year == year)
                .ToList();
        }
    }
}
