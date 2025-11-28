using Microsoft.Data.Sqlite;
using System.IO;
using System;
using System.Collections.Generic;
using EJERCICO1.Class;
using EJERCICO1.interfaz;

namespace EJERCICO1.Data
{
    //gestionar empleados
    public class EmpleadoRepositorioSQLite : IEmpleadoRepositorio
    {
        private readonly string _conn = Database.ConnectionString;

        public Empleado CrearEmpleado(Empleado empleado)
        {
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            
            using (var fk = new SqliteCommand("PRAGMA foreign_keys = ON;", conn)) fk.ExecuteNonQuery();

            var sql = @"INSERT INTO Empleado (NombreCompleto, Departamento, Posicion, Activo)
                        VALUES (@nombre, @dep, @pos, @activo);
                        SELECT last_insert_rowid();";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nombre", empleado.NombreCompleto);
            cmd.Parameters.AddWithValue("@dep", empleado.Departamento);
            cmd.Parameters.AddWithValue("@pos", empleado.Posicion);
            cmd.Parameters.AddWithValue("@activo", empleado.Activo ? 1 : 0);

            long newId = (long)cmd.ExecuteScalar();
            empleado.Id = (int)newId;
            return empleado;
        }

        // Obtener empleado por ID

        public Empleado ObtenerEmpleadoPorId(int id)
        {
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = "SELECT Id, NombreCompleto, Departamento, Posicion, Activo FROM Empleado WHERE Id = @id";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Empleado(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetInt32(4) == 1
                );
            }

            return null;
        }

        // Obtener todos los empleados

        public List<Empleado> ObtenerTodosLosEmpleados()
        {
            var list = new List<Empleado>();
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = "SELECT Id, NombreCompleto, Departamento, Posicion, Activo FROM Empleado";
            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Empleado(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetInt32(4) == 1
                ));
            }

            return list;
        }

        // Actualizar datos de un empleado

        public void ActualizarEmpleado(Empleado empleado)
        {
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = @"UPDATE Empleado
                        SET NombreCompleto = @nombre,
                            Departamento = @dep,
                            Posicion = @pos,
                            Activo = @activo
                        WHERE Id = @id";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nombre", empleado.NombreCompleto);
            cmd.Parameters.AddWithValue("@dep", empleado.Departamento);
            cmd.Parameters.AddWithValue("@pos", empleado.Posicion);
            cmd.Parameters.AddWithValue("@activo", empleado.Activo ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", empleado.Id);
            cmd.ExecuteNonQuery();
        }

        // Desactivar un empleado

        public void DesactivarEmpleado(int id)
        {
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = "UPDATE Empleado SET Activo = 0 WHERE Id = @id";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }



    //Gestionar fichajes
    public class FichajeRepositorioSQLite : IFichajeRepositorio
    {
        private readonly string _conn = Database.ConnectionString;

        // Crear un nuevo registro de fichaje

        public RegistroFichaje CrearRegistro(RegistroFichaje registro)
        {
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = @"INSERT INTO RegistroFichaje (EmpleadoId, Fecha, HoraEntrada, HoraSalida)
                        VALUES (@emp, @fecha, @entrada, @salida);
                        SELECT last_insert_rowid();";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@emp", registro.EmpleadoId);
            cmd.Parameters.AddWithValue("@fecha", registro.Fecha.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@entrada", registro.HoraEntrada.ToString("o"));
            cmd.Parameters.AddWithValue("@salida",
                registro.HoraSalida.HasValue ? registro.HoraSalida.Value.ToString("o") : (object)DBNull.Value);

            long newId = (long)cmd.ExecuteScalar();
            registro.Id = (int)newId;
            return registro;
        }

        // Actualizar salida de un registro de fichaje

        public void ActualizarSalida(int idRegistro, DateTime horaSalida)
        {
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = "UPDATE RegistroFichaje SET HoraSalida = @hora WHERE Id = @id";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@hora", horaSalida.ToString("o"));
            cmd.Parameters.AddWithValue("@id", idRegistro);
            cmd.ExecuteNonQuery();
        }

        // Obtener registros de fichaje por empleado    

        public List<RegistroFichaje> ObtenerFichajesPorEmpleado(int empleadoId)
        {
            var list = new List<RegistroFichaje>();
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = @"SELECT Id, EmpleadoId, Fecha, HoraEntrada, HoraSalida 
                        FROM RegistroFichaje 
                        WHERE EmpleadoId = @emp 
                        ORDER BY Fecha, HoraEntrada";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@emp", empleadoId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DateTime? salida = reader.IsDBNull(4) ? null : DateTime.Parse(reader.GetString(4));

                list.Add(new RegistroFichaje(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    DateTime.Parse(reader.GetString(2)),
                    DateTime.Parse(reader.GetString(3)),
                    salida
                ));
            }

            return list;
        }

        // Obtener registros de fichaje por mes y año
        public List<RegistroFichaje> ObtenerFichajesPorMesAnio(int mes, int anio)
        {
            var list = new List<RegistroFichaje>();
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = @"SELECT Id, EmpleadoId, Fecha, HoraEntrada, HoraSalida 
                        FROM RegistroFichaje
                        WHERE strftime('%m', Fecha) = @mes 
                        AND strftime('%Y', Fecha) = @anio";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@mes", mes.ToString("00"));
            cmd.Parameters.AddWithValue("@anio", anio.ToString());

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DateTime? salida = reader.IsDBNull(4) ? null : DateTime.Parse(reader.GetString(4));

                list.Add(new RegistroFichaje(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    DateTime.Parse(reader.GetString(2)),
                    DateTime.Parse(reader.GetString(3)),
                    salida
                ));
            }

            return list;
        }

        // Obtener el último registro abierto (sin hora de salida) de un empleado

        public RegistroFichaje ObtenerUltimoRegistroAbierto(int empleadoId)
        {
            using var conn = new SqliteConnection(_conn);
            conn.Open();

            var sql = @"SELECT Id, EmpleadoId, Fecha, HoraEntrada, HoraSalida 
                        FROM RegistroFichaje
                        WHERE EmpleadoId = @emp 
                        AND HoraSalida IS NULL
                        ORDER BY Fecha DESC, HoraEntrada DESC
                        LIMIT 1";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@emp", empleadoId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new RegistroFichaje(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    DateTime.Parse(reader.GetString(2)),
                    DateTime.Parse(reader.GetString(3)),
                    null
                );
            }

            return null;
        }
    }
        //Database

    public static class Database
    {
        public static string DbFile = "ejercicio1.db";
        public static string ConnectionString => $"Data Source={DbFile}";

        public static void EnsureDatabase()
        {
            
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            
            using (var fk = new SqliteCommand("PRAGMA foreign_keys = ON;", conn)) fk.ExecuteNonQuery();

            string sqlEmpleado = @"
                CREATE TABLE IF NOT EXISTS Empleado (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    NombreCompleto TEXT NOT NULL,
                    Departamento TEXT NOT NULL,
                    Posicion TEXT NOT NULL,
                    Activo INTEGER NOT NULL
                );";

            string sqlFichaje = @"
                CREATE TABLE IF NOT EXISTS RegistroFichaje (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmpleadoId INTEGER NOT NULL,
                    Fecha TEXT NOT NULL,
                    HoraEntrada TEXT NOT NULL,
                    HoraSalida TEXT,
                    FOREIGN KEY (EmpleadoId) REFERENCES Empleado(Id)
                );";

            using var cmd1 = new SqliteCommand(sqlEmpleado, conn);
            cmd1.ExecuteNonQuery();

            using var cmd2 = new SqliteCommand(sqlFichaje, conn);
            cmd2.ExecuteNonQuery();
        }
    }
}

