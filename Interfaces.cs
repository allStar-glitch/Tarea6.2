using System;
using System.Collections.Generic;
using EJERCICO1.Class;

namespace EJERCICO1.interfaz
{
    public interface IEmpleadoRepositorio
    {
        Empleado CrearEmpleado(Empleado empleado);
        Empleado ObtenerEmpleadoPorId(int id);
        List<Empleado> ObtenerTodosLosEmpleados();
        void ActualizarEmpleado(Empleado empleado);
        void DesactivarEmpleado(int id);
    }
}

namespace EJERCICO1.interfaz
{
    public interface IFichajeRepositorio
    {
        RegistroFichaje CrearRegistro(RegistroFichaje registro);
        void ActualizarSalida(int idRegistro, DateTime horaSalida);
        List<RegistroFichaje> ObtenerFichajesPorEmpleado(int empleadoId);
        List<RegistroFichaje> ObtenerFichajesPorMesAnio(int mes, int anio);
        RegistroFichaje ObtenerUltimoRegistroAbierto(int empleadoId);
    }
}
