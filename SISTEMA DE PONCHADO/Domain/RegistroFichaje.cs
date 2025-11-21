using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TempoControl.Domain
{
    // Entidad Fichaje (Tabla "Fichajes")
    public class RegistroFichaje
    {
        [Key]
        public int Id { get; set; }

        public int EmpleadoId { get; set; } // FK

        [ForeignKey("EmpleadoId")]
        public Empleado? Empleado { get; set; }

        public DateTime FechaHoraEntrada { get; set; }

        public DateTime? FechaHoraSalida { get; set; } // Nullable (sin salida aún)
    }
}
