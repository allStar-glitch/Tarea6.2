using System;
using EJERCICO1.Data;
using EJERCICO1.Logica;

namespace EJERCICO1.program
{
    class Program
    {
        static void Main(string[] args)
        {
            // Asegurar BD y tablas
            Database.EnsureDatabase();

            // Repositorios
            var empRepo = new EmpleadoRepositorioSQLite();
            var fichRepo = new FichajeRepositorioSQLite();

            // Servicios
            var empService = new EmpleadoService(empRepo);
            var fichService = new FichajeService(fichRepo, empRepo);
            var reporteService = new ReporteService(fichRepo, empRepo);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n\t\t\t |------------------------------|");
                Console.WriteLine("\t\t\t |         MENÚ PRINCIPAL       |");
                Console.WriteLine("\t\t\t |------------------------------|");
                Console.WriteLine("\t\t\t | 1. Gestionar empleados       |");
                Console.WriteLine("\t\t\t | 2. Registrar entrada         |");
                Console.WriteLine("\t\t\t | 3. Registrar salida          |");
                Console.WriteLine("\t\t\t | 4. Ver fichajes              |");
                Console.WriteLine("\t\t\t | 5. Generar reporte mensual   |");
                Console.WriteLine("\t\t\t | 0. Salir                     |");
                Console.WriteLine("\t\t\t |------------------------------|\n");
                Console.Write("Seleccione una opción: ");
                
                var opt = Console.ReadLine();

                try
                {
                    switch (opt)
                    {
                        case "1": MenuEmpleados(empService); break;
                        case "2": RegistrarEntrada(fichService); break;
                        case "3": RegistrarSalida(fichService); break;
                        case "4": VerFichajes(fichService); break;
                        case "5": GenerarReporte(reporteService); break;
                        case "0": return;
                        default: Console.WriteLine("Opción inválida."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }
        }

        //SUBMENÚ EMPLEADOS
        static void MenuEmpleados(EmpleadoService service)
        {
            Console.Clear();
            Console.WriteLine("\n\t\t\t |------------------------------|");
            Console.WriteLine("\t\t\t |    GESTIÓN DE EMPLEADOS      |");
            Console.WriteLine("\t\t\t |------------------------------|");
            Console.WriteLine("\t\t\t | 1. Crear empleado            |");
            Console.WriteLine("\t\t\t | 2. Listar empleados          |");
            Console.WriteLine("\t\t\t | 3. Buscar por ID             |");
            Console.WriteLine("\t\t\t | 4. Actualizar empleado       |");
            Console.WriteLine("\t\t\t | 5. Desactivar empleado       |");
            Console.WriteLine("\t\t\t | 0. Volver                    |");
            Console.WriteLine("\t\t\t |------------------------------|\n");
            Console.Write("Seleccione una opción: ");

            var op = Console.ReadLine();

            switch (op)
            {
                case "1": CrearEmpleado(service); break;
                case "2": ListarEmpleados(service); break;
                case "3": BuscarEmpleado(service); break;
                case "4": ActualizarEmpleado(service); break;
                case "5": DesactivarEmpleado(service); break;
                default: break;
            }
        }

        static void CrearEmpleado(EmpleadoService service)
        {
            Console.Write("Nombre completo: ");
            var nombre = Console.ReadLine();
            Console.Write("Departamento: ");
            var dep = Console.ReadLine();
            Console.Write("Posición: ");
            var pos = Console.ReadLine();

            var emp = service.CrearEmpleado(nombre, dep, pos);
            Console.WriteLine($"Empleado creado con ID {emp.Id}");
        }

        static void ListarEmpleados(EmpleadoService service)
        {
            var list = service.ObtenerTodos();
            Console.WriteLine("ID | Nombre | Departamento | Posición | Activo");
            foreach (var e in list)
            {
                Console.WriteLine($"{e.Id} | {e.NombreCompleto} | {e.Departamento} | {e.Posicion} | {e.Activo}");
            }
        }

        static void BuscarEmpleado(EmpleadoService service)
        {
            Console.Write("ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido"); return; }
            var e = service.ObtenerEmpleadoPorId(id);
            if (e == null) { Console.WriteLine("No encontrado."); return; }
            Console.WriteLine($"{e.Id} | {e.NombreCompleto} | {e.Departamento} | {e.Posicion} | Activo: {e.Activo}");
        }

        static void ActualizarEmpleado(EmpleadoService service)
        {
            Console.Write("ID a actualizar: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido"); return; }
            var emp = service.ObtenerEmpleadoPorId(id);
            if (emp == null) { Console.WriteLine("No encontrado."); return; }

            Console.Write($"Nombre ({emp.NombreCompleto}): ");
            var nombre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nombre)) emp.NombreCompleto = nombre;

            Console.Write($"Departamento ({emp.Departamento}): ");
            var dep = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dep)) emp.Departamento = dep;

            Console.Write($"Posición ({emp.Posicion}): ");
            var pos = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(pos)) emp.Posicion = pos;

            service.ActualizarEmpleado(emp);
            Console.WriteLine("Empleado actualizado.");
        }

        static void DesactivarEmpleado(EmpleadoService service)
        {
            Console.Write("ID a desactivar: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido"); return; }
            service.DesactivarEmpleado(id);
            Console.WriteLine("Empleado desactivado.");
        }

        //FICHAJES
        static void RegistrarEntrada(FichajeService service)
        {
            Console.Write("ID del empleado: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido"); return; }
            var now = DateTime.Now;
            var reg = service.RegistrarEntrada(id, now);
            Console.WriteLine($"Entrada registrada (ID fichaje {reg.Id}) Hora: {reg.HoraEntrada}");
        }

        static void RegistrarSalida(FichajeService service)
        {
            Console.Write("ID del empleado: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido"); return; }
            var now = DateTime.Now;
            service.RegistrarSalida(id, now);
            Console.WriteLine("Salida registrada.");
        }

        static void VerFichajes(FichajeService service)
        {
            Console.Write("ID del empleado: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID inválido"); return; }
            var regs = service.ObtenerFichajesEmpleado(id);
            Console.WriteLine("Fecha | Entrada | Salida");
            foreach (var r in regs)
            {
                Console.WriteLine($"{r.Fecha.ToShortDateString()} | {r.HoraEntrada:HH:mm} | {(r.HoraSalida.HasValue ? r.HoraSalida.Value.ToString("HH:mm") : "--")}");
            }
        }

        //REPORTES
        static void GenerarReporte(ReporteService service)
        {
            Console.Write("Mes (1-12): ");
            if (!int.TryParse(Console.ReadLine(), out int mes)) { Console.WriteLine("Mes inválido"); return; }
            Console.Write("Año: ");
            if (!int.TryParse(Console.ReadLine(), out int anio)) { Console.WriteLine("Año inválido"); return; }

            var reporte = service.GenerarReporte(mes, anio);
            Console.WriteLine("Empleado | Días trabajados | Horas trabajadas");
            foreach (var r in reporte)
            {
                Console.WriteLine($"{r.NombreEmpleado} | {r.DiasTrabajados} | {r.HorasTotales}");
            }
        }
    }
}
