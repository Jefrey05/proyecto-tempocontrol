using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TempoControl.Domain
{
    // Entidad Empleado (Tabla "Empleados")
    public class Empleado
    {
        [Key] // PK
        public int Id { get; set; }

        public string? NombreCompleto { get; set; } // Nullable

        public string? Departamento { get; set; }

        public string? Posicion { get; set; }

        // Borrado lógico
        public bool Activo { get; set; } = true;

        // Relación 1:N con Fichajes
        public List<RegistroFichaje> Fichajes { get; set; } = new List<RegistroFichaje>();
    }
}
