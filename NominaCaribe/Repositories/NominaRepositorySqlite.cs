
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using NominaCaribe.Models;

namespace NominaCaribe.Repositories
{
    // Implementacion repositorio de nomina usando SQLite
    public class NominaRepositorySqlite : INominaRepository
    {
        private readonly string _connectionString;

        public NominaRepositorySqlite(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(Nomina n)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Nominas (EmpleadoId, Mes, Anio, SalarioBruto, MontoAFP, MontoARS, SalarioNeto)
                VALUES ($empleadoId, $mes, $anio, $salarioBruto, $montoAFP, $montoARS, $salarioNeto);
            ";
            cmd.Parameters.AddWithValue("$empleadoId", n.EmpleadoId);
            cmd.Parameters.AddWithValue("$mes", n.Mes);
            cmd.Parameters.AddWithValue("$anio", n.Anio);
            cmd.Parameters.AddWithValue("$salarioBruto", n.SalarioBruto);
            cmd.Parameters.AddWithValue("$montoAFP", n.MontoAFP);
            cmd.Parameters.AddWithValue("$montoARS", n.MontoARS);
            cmd.Parameters.AddWithValue("$salarioNeto", n.SalarioNeto);

            cmd.ExecuteNonQuery();
        }

        public List<(Nomina nomina, Empleado empleado)> GetByMesAnio(int mes, int anio)
        {
            var lista = new List<(Nomina, Empleado)>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT 
                    n.Id, n.EmpleadoId, n.Mes, n.Anio,
                    n.SalarioBruto, n.MontoAFP, n.MontoARS, n.SalarioNeto,
                    e.Id, e.Codigo, e.Nombre, e.Departamento, e.SalarioBase
                FROM Nominas n
                JOIN Empleados e ON n.EmpleadoId = e.Id
                WHERE n.Mes = $mes AND n.Anio = $anio;
            ";
            cmd.Parameters.AddWithValue("$mes", mes);
            cmd.Parameters.AddWithValue("$anio", anio);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var nomina = new Nomina
                {
                    Id = reader.GetInt32(0),
                    EmpleadoId = reader.GetInt32(1),
                    Mes = reader.GetInt32(2),
                    Anio = reader.GetInt32(3),
                    SalarioBruto = reader.GetDecimal(4),
                    MontoAFP = reader.GetDecimal(5),
                    MontoARS = reader.GetDecimal(6),
                    SalarioNeto = reader.GetDecimal(7)
                };

                var empleado = new Empleado
                {
                    Id = reader.GetInt32(8),
                    Codigo = reader.GetString(9),
                    Nombre = reader.GetString(10),
                    Departamento = reader.GetString(11),
                    SalarioBase = reader.GetDecimal(12)
                };

                lista.Add((nomina, empleado));
            }
            return lista;
        }

        public decimal GetTotalPagado(int mes, int anio)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT IFNULL(SUM(SalarioNeto), 0)
                FROM Nominas
                WHERE Mes = $mes AND Anio = $anio;
            ";
            cmd.Parameters.AddWithValue("$mes", mes);
            cmd.Parameters.AddWithValue("$anio", anio);

            var result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                return Convert.ToDecimal(result);
            }
            return 0m;
        }
    }
}
