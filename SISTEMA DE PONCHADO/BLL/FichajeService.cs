using System;
using System.Collections.Generic;
using System.Linq;
using TempoControl.DataAccess;
using TempoControl.Domain;

namespace TempoControl.BusinessLogic
{
    // Lógica de Negocio para Fichajes y Reportes
    public class FichajeService
    {
        private readonly FichajeRepository _repository;
        private readonly EmpleadoRepository _empleadoRepository;

        public FichajeService(FichajeRepository repository, EmpleadoRepository empleadoRepository)
        {
            _repository = repository;
            _empleadoRepository = empleadoRepository;
        }

        // Registrar Entrada (Valida estado previo)
        public string RegistrarEntrada(int empleadoId)
        {
            var empleado = _empleadoRepository.GetById(empleadoId);
            if (empleado == null || !empleado.Activo) return "Empleado no encontrado o inactivo.";

            var ultimoFichaje = _repository.GetLastFichajeForEmployee(empleadoId);
            if (ultimoFichaje != null && ultimoFichaje.FechaHoraSalida == null)
            {
                return "El empleado ya tiene una entrada registrada sin salida.";
            }

            var nuevoFichaje = new RegistroFichaje
            {
                EmpleadoId = empleadoId,
                FechaHoraEntrada = DateTime.Now
            };
            _repository.Add(nuevoFichaje);
            return $"Entrada registrada para {empleado.NombreCompleto} a las {nuevoFichaje.FechaHoraEntrada}.";
        }

        // Registrar Salida (Cierra entrada abierta)
        public string RegistrarSalida(int empleadoId)
        {
            var empleado = _empleadoRepository.GetById(empleadoId);
            if (empleado == null || !empleado.Activo) return "Empleado no encontrado o inactivo.";

            var ultimoFichaje = _repository.GetLastFichajeForEmployee(empleadoId);
            if (ultimoFichaje == null || ultimoFichaje.FechaHoraSalida != null)
            {
                return "No hay una entrada activa para registrar salida.";
            }

            ultimoFichaje.FechaHoraSalida = DateTime.Now;
            _repository.Update(ultimoFichaje);
            return $"Salida registrada para {empleado.NombreCompleto} a las {ultimoFichaje.FechaHoraSalida}.";
        }

        // Generar Reporte Mensual
        public void GenerarReporteMensual(int mes, int anio)
        {
            var fichajes = _repository.GetByMonth(mes, anio);
            
            // Agrupación y cálculo de totales
            var reporte = fichajes.GroupBy(f => f.Empleado)
                                  .Select(g => new
                                  {
                                      Empleado = g.Key,
                                      DiasTrabajados = g.Select(f => f.FechaHoraEntrada.Date).Distinct().Count(),
                                      HorasTotales = g.Sum(f => ((f.FechaHoraSalida ?? DateTime.Now) - f.FechaHoraEntrada).TotalHours)
                                  });

            Console.WriteLine($"--- Reporte Mensual: {mes}/{anio} ---");
            foreach (var item in reporte)
            {
                Console.WriteLine($"Empleado: {item.Empleado.NombreCompleto} | Días: {item.DiasTrabajados} | Horas: {item.HorasTotales:F2}");
            }
        }
    }
}
