using System;
using System.Collections.Generic;
using EJERCICO1.interfaz;
using EJERCICO1.Class;
using System.Linq;

namespace EJERCICO1.Logica
{
    //gestionar empleados
    public class EmpleadoService
    {
        private readonly IEmpleadoRepositorio _repo;

        public EmpleadoService(IEmpleadoRepositorio repo)
        {
            _repo = repo;
        }

        // Crear un nuevo empleado

        public Empleado CrearEmpleado(string nombreCompleto, string departamento, string posicion)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto))
                throw new ArgumentException("Nombre no puede estar vacío.");

            var nuevo = new Empleado
            {
                NombreCompleto = nombreCompleto,
                Departamento = departamento,
                Posicion = posicion,
                Activo = true
            };

            return _repo.CrearEmpleado(nuevo);
        }

        // Obtener empleado por ID

        public Empleado ObtenerEmpleadoPorId(int id)
        {
            if (id <= 0) throw new ArgumentException("ID inválido.");
            return _repo.ObtenerEmpleadoPorId(id);
        }

        // Obtener todos los empleados

        public List<Empleado> ObtenerTodos()
        {
            return _repo.ObtenerTodosLosEmpleados();
        }

        // Actualizar datos de un empleado

        public void ActualizarEmpleado(Empleado empleado)
        {
            if (empleado == null) throw new ArgumentException("Empleado nulo.");
            if (string.IsNullOrWhiteSpace(empleado.NombreCompleto)) throw new ArgumentException("Nombre no puede estar vacío.");
            _repo.ActualizarEmpleado(empleado);
        }

        // Desactivar un empleado

        public void DesactivarEmpleado(int id)
        {
            var emp = _repo.ObtenerEmpleadoPorId(id);
            if (emp == null) throw new InvalidOperationException("Empleado no encontrado.");
            if (!emp.Activo) throw new InvalidOperationException("Empleado ya inactivo.");
            _repo.DesactivarEmpleado(id);
        }
    }

    //gestionar fichajes

    public class FichajeService
    {
        private readonly IFichajeRepositorio _fichRepo;
        private readonly IEmpleadoRepositorio _empRepo;

        public FichajeService(IFichajeRepositorio fichRepo, IEmpleadoRepositorio empRepo)
        {
            _fichRepo = fichRepo;
            _empRepo = empRepo;
        }

        // Registrar entrada de un empleado

        public RegistroFichaje RegistrarEntrada(int empleadoId, DateTime horaEntrada)
        {
            var emp = _empRepo.ObtenerEmpleadoPorId(empleadoId);
            if (emp == null) throw new InvalidOperationException("Empleado no encontrado.");
            if (!emp.Activo) throw new InvalidOperationException("Empleado inactivo.");

            var abierto = _fichRepo.ObtenerUltimoRegistroAbierto(empleadoId);
            if (abierto != null) throw new InvalidOperationException("Ya existe una entrada sin salida registrada.");

            var registro = new RegistroFichaje
            {
                EmpleadoId = empleadoId,
                Fecha = horaEntrada.Date,
                HoraEntrada = horaEntrada,
                HoraSalida = null
            };

            return _fichRepo.CrearRegistro(registro);
        }

        // Registrar salida de un empleado

        public void RegistrarSalida(int empleadoId, DateTime horaSalida)
        {
            var abierto = _fichRepo.ObtenerUltimoRegistroAbierto(empleadoId);
            if (abierto == null) throw new InvalidOperationException("No hay una entrada abierta para este empleado.");

            if (horaSalida < abierto.HoraEntrada) throw new InvalidOperationException("Hora de salida anterior a la hora de entrada.");

            _fichRepo.ActualizarSalida(abierto.Id, horaSalida);
        }

        // Obtener todos los fichajes de un empleado

        public List<RegistroFichaje> ObtenerFichajesEmpleado(int empleadoId)
        {
            return _fichRepo.ObtenerFichajesPorEmpleado(empleadoId);
        }
    }

    //representar una entrada en el reporte

    public class ReporteEntry
    {
        public int EmpleadoId { get; set; }
        public string NombreEmpleado { get; set; }
        public int DiasTrabajados { get; set; }
        public double HorasTotales { get; set; }
    }

    //generar reportes

    public class ReporteService
    {
        private readonly IFichajeRepositorio _fichRepo;
        private readonly IEmpleadoRepositorio _empRepo;

        public ReporteService(IFichajeRepositorio fichRepo, IEmpleadoRepositorio empRepo)
        {
            _fichRepo = fichRepo;
            _empRepo = empRepo;
        }

        // Generar reporte mensual de horas trabajadas por empleado

        public List<ReporteEntry> GenerarReporte(int mes, int anio)
        {
            var empleados = _empRepo.ObtenerTodosLosEmpleados();
            var fichajes = _fichRepo.ObtenerFichajesPorMesAnio(mes, anio);

            var reporte = new List<ReporteEntry>();

            foreach (var emp in empleados)
            {
                var registros = fichajes.Where(f => f.EmpleadoId == emp.Id).ToList();

                int dias = 0;
                double horas = 0;

                foreach (var r in registros)
                {
                    if (r.HoraSalida.HasValue)
                    {
                        dias++;
                        horas += (r.HoraSalida.Value - r.HoraEntrada).TotalHours;
                    }
                }

                reporte.Add(new ReporteEntry
                {
                    EmpleadoId = emp.Id,
                    NombreEmpleado = emp.NombreCompleto,
                    DiasTrabajados = dias,
                    HorasTotales = Math.Round(horas, 2)
                });
            }

            return reporte;
        }
    }
}
