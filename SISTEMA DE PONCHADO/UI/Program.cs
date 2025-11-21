using System;
using TempoControl.BusinessLogic;
using TempoControl.DataAccess;
using TempoControl.Domain;

namespace TempoControl.UI
{
    // Clase Principal (UI Consola)
    class Program
    {
        static void Main(string[] args)
        {
            // Setup BD y Dependencias
            using var context = new AppDbContext();
            
            // Code-First: Crear BD si no existe
            context.Database.EnsureCreated();

            // Repositorios (DAL)
            var empleadoRepo = new EmpleadoRepository(context);
            var fichajeRepo = new FichajeRepository(context);

            // Servicios (BLL)
            var empleadoService = new EmpleadoService(empleadoRepo);
            var fichajeService = new FichajeService(fichajeRepo, empleadoRepo);

            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== TempoControl - Sistema de Ponchado ===");
                Console.WriteLine("1. Gestión de Empleados");
                Console.WriteLine("2. Registrar Entrada/Salida");
                Console.WriteLine("3. Reportes");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        MenuEmpleados(empleadoService);
                        break;
                    case "2":
                        MenuFichaje(fichajeService);
                        break;
                    case "3":
                        MenuReportes(fichajeService);
                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static void MenuEmpleados(EmpleadoService service)
        {
            Console.Clear();
            Console.WriteLine("--- Gestión de Empleados ---");
            Console.WriteLine("1. Crear Empleado");
            Console.WriteLine("2. Listar Empleados");
            Console.WriteLine("3. Actualizar Empleado");
            Console.WriteLine("4. Desactivar Empleado");
            Console.WriteLine("5. Buscar por Nombre");
            Console.WriteLine("6. Volver");
            Console.Write("Seleccione una opción: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Nombre Completo: ");
                    string nombre = Console.ReadLine() ?? string.Empty;
                    Console.Write("Departamento: ");
                    string depto = Console.ReadLine() ?? string.Empty;
                    Console.Write("Posición: ");
                    string pos = Console.ReadLine() ?? string.Empty;
                    var nuevoEmpleado = service.CrearEmpleado(nombre, depto, pos);
                    Console.WriteLine($"Empleado creado con éxito. ID ASIGNADO: {nuevoEmpleado.Id}");
                    Console.ReadKey();
                    break;
                case "2":
                    var empleados = service.ObtenerTodos();
                    foreach (var e in empleados)
                    {
                        Console.WriteLine($"ID: {e.Id} | Nombre: {e.NombreCompleto} | Dept: {e.Departamento} | Activo: {e.Activo}");
                    }
                    Console.ReadKey();
                    break;
                case "3":
                    Console.Write("ID del Empleado a actualizar: ");
                    if (int.TryParse(Console.ReadLine(), out int idUpd))
                    {
                        Console.Write("Nuevo Nombre: ");
                        string nNombre = Console.ReadLine() ?? string.Empty;
                        Console.Write("Nuevo Departamento: ");
                        string nDepto = Console.ReadLine() ?? string.Empty;
                        Console.Write("Nueva Posición: ");
                        string nPos = Console.ReadLine() ?? string.Empty;
                        service.ActualizarEmpleado(idUpd, nNombre, nDepto, nPos);
                        Console.WriteLine("Empleado actualizado.");
                    }
                    break;
                case "4":
                    Console.Write("ID del Empleado a desactivar: ");
                    if (int.TryParse(Console.ReadLine(), out int idDel))
                    {
                        service.DesactivarEmpleado(idDel);
                        Console.WriteLine("Empleado desactivado.");
                    }
                    break;
                case "5":
                    Console.Write("Ingrese nombre a buscar: ");
                    string busqueda = Console.ReadLine() ?? string.Empty;
                    var resultados = service.BuscarPorNombre(busqueda);
                    Console.WriteLine("--- Resultados ---");
                    foreach (var e in resultados)
                    {
                        Console.WriteLine($"ID: {e.Id} | Nombre: {e.NombreCompleto} | Dept: {e.Departamento} | Activo: {e.Activo}");
                    }
                    Console.ReadKey();
                    break;
            }
        }

        static void MenuFichaje(FichajeService service)
        {
            Console.Clear();
            Console.WriteLine("--- Registro de Fichaje ---");
            Console.Write("Ingrese ID del Empleado: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("1. Entrada");
                Console.WriteLine("2. Salida");
                Console.Write("Seleccione acción: ");
                var accion = Console.ReadLine();
                if (accion == "1")
                {
                    Console.WriteLine(service.RegistrarEntrada(id));
                }
                else if (accion == "2")
                {
                    Console.WriteLine(service.RegistrarSalida(id));
                }
                else
                {
                    Console.WriteLine("Opción inválida.");
                }
                Console.ReadKey();
            }
        }

        static void MenuReportes(FichajeService service)
        {
            Console.Clear();
            Console.WriteLine("--- Reportes ---");
            Console.Write("Mes (1-12): ");
            if (int.TryParse(Console.ReadLine(), out int mes))
            {
                Console.Write("Año: ");
                if (int.TryParse(Console.ReadLine(), out int anio))
                {
                    service.GenerarReporteMensual(mes, anio);
                    Console.ReadKey();
                }
            }
        }
    }
}
