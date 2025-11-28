using System;

namespace EJERCICO1.Class
{
    public class Empleado
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Departamento { get; set; }
        public string Posicion { get; set; }
        public bool Activo { get; set; }

        public Empleado() { }

        public Empleado(int id, string nombreCompleto, string departamento, string posicion, bool activo = true)
        {
            Id = id;
            NombreCompleto = nombreCompleto;
            Departamento = departamento;
            Posicion = posicion;
            Activo = activo;
        }
    }
}

namespace EJERCICO1.Class
{
    public class RegistroFichaje
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public DateTime Fecha { get; set; }           // Fecha del día (yyyy-MM-dd)
        public DateTime HoraEntrada { get; set; }     // Hora de entrada completa
        public DateTime? HoraSalida { get; set; }     // Puede ser null si no se registró salida

        public RegistroFichaje() { }

        public RegistroFichaje(int id, int empleadoId, DateTime fecha, DateTime horaEntrada, DateTime? horaSalida)
        {
            Id = id;
            EmpleadoId = empleadoId;
            Fecha = fecha;
            HoraEntrada = horaEntrada;
            HoraSalida = horaSalida;
        }
    }
}
