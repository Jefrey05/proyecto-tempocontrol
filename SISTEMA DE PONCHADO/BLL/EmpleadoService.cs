using System;
using System.Collections.Generic;
using TempoControl.DataAccess;
using TempoControl.Domain;

namespace TempoControl.BusinessLogic
{
    // Lógica de Negocio para Empleados
    public class EmpleadoService
    {
        private readonly EmpleadoRepository _repository;

        // Inyección de Dependencias
        public EmpleadoService(EmpleadoRepository repository)
        {
            _repository = repository;
        }

        // Crear Empleado
        public Empleado CrearEmpleado(string nombre, string departamento, string posicion)
        {
            var empleado = new Empleado
            {
                NombreCompleto = nombre,
                Departamento = departamento,
                Posicion = posicion,
                Activo = true
            };
            _repository.Add(empleado);
            return empleado;
        }

        // Buscar por nombre (parcial)
        public IEnumerable<Empleado> BuscarPorNombre(string nombre)
        {
            return _repository.Find(e => e.NombreCompleto.ToLower().Contains(nombre.ToLower()));
        }

        // Listar todos
        public IEnumerable<Empleado> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        // Obtener por ID
        public Empleado ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        // Actualizar datos
        public void ActualizarEmpleado(int id, string nombre, string departamento, string posicion)
        {
            var empleado = _repository.GetById(id);
            if (empleado != null)
            {
                empleado.NombreCompleto = nombre;
                empleado.Departamento = departamento;
                empleado.Posicion = posicion;
                _repository.Update(empleado);
            }
        }

        // Desactivar (Borrado lógico)
        public void DesactivarEmpleado(int id)
        {
            var empleado = _repository.GetById(id);
            if (empleado != null)
            {
                empleado.Activo = false;
                _repository.Update(empleado);
            }
        }
    }
}
