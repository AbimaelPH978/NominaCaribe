
using Microsoft.Data.Sqlite;

namespace NominaCaribe.Data
{
    // Clase que crea las tablas si no existen
    public static class DatabaseInitializer
    {
        public static void Initialize(string connectionString)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            // Tabla Empleados
            var cmdEmpleados = connection.CreateCommand();
            cmdEmpleados.CommandText = @"
                CREATE TABLE IF NOT EXISTS Empleados (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Codigo TEXT NOT NULL UNIQUE,
                    Nombre TEXT NOT NULL,
                    Departamento TEXT NOT NULL,
                    SalarioBase REAL NOT NULL
                );
            ";
            cmdEmpleados.ExecuteNonQuery();

            // Tabla Nominas
            var cmdNominas = connection.CreateCommand();
            cmdNominas.CommandText = @"
                CREATE TABLE IF NOT EXISTS Nominas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmpleadoId INTEGER NOT NULL,
                    Mes INTEGER NOT NULL,
                    Anio INTEGER NOT NULL,
                    SalarioBruto REAL NOT NULL,
                    MontoAFP REAL NOT NULL,
                    MontoARS REAL NOT NULL,
                    SalarioNeto REAL NOT NULL,
                    FOREIGN KEY (EmpleadoId) REFERENCES Empleados(Id)
                );
            ";
            cmdNominas.ExecuteNonQuery();
        }
    }
}
