
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using NominaCaribe.Models;

namespace NominaCaribe.Repositories
{
    // Implementacion repositorio de empleados usando SQLite
    public class EmpleadoRepositorySqlite : IEmpleadoRepository
    {
        private readonly string _connectionString;

        public EmpleadoRepositorySqlite(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Empleado> GetAll()
        {
            var lista = new List<Empleado>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Codigo, Nombre, Departamento, SalarioBase FROM Empleados;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Empleado
                {
                    Id = reader.GetInt32(0),
                    Codigo = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Departamento = reader.GetString(3),
                    SalarioBase = reader.GetDecimal(4)
                });
            }
            return lista;
        }

        public Empleado? GetById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Codigo, Nombre, Departamento, SalarioBase FROM Empleados WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Empleado
                {
                    Id = reader.GetInt32(0),
                    Codigo = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Departamento = reader.GetString(3),
                    SalarioBase = reader.GetDecimal(4)
                };
            }
            return null;
        }

        public Empleado? GetByCodigo(string codigo)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Codigo, Nombre, Departamento, SalarioBase FROM Empleados WHERE Codigo = $codigo;";
            cmd.Parameters.AddWithValue("$codigo", codigo);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Empleado
                {
                    Id = reader.GetInt32(0),
                    Codigo = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Departamento = reader.GetString(3),
                    SalarioBase = reader.GetDecimal(4)
                };
            }
            return null;
        }

        public void Add(Empleado e)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Empleados (Codigo, Nombre, Departamento, SalarioBase)
                VALUES ($codigo, $nombre, $departamento, $salarioBase);
            ";
            cmd.Parameters.AddWithValue("$codigo", e.Codigo);
            cmd.Parameters.AddWithValue("$nombre", e.Nombre);
            cmd.Parameters.AddWithValue("$departamento", e.Departamento);
            cmd.Parameters.AddWithValue("$salarioBase", e.SalarioBase);

            cmd.ExecuteNonQuery();
        }

        public void Update(Empleado e)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Empleados
                SET Codigo = $codigo,
                    Nombre = $nombre,
                    Departamento = $departamento,
                    SalarioBase = $salarioBase
                WHERE Id = $id;
            ";
            cmd.Parameters.AddWithValue("$codigo", e.Codigo);
            cmd.Parameters.AddWithValue("$nombre", e.Nombre);
            cmd.Parameters.AddWithValue("$departamento", e.Departamento);
            cmd.Parameters.AddWithValue("$salarioBase", e.SalarioBase);
            cmd.Parameters.AddWithValue("$id", e.Id);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Empleados WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
