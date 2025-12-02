
using System.Collections.Generic;
using NominaCaribe.Models;

namespace NominaCaribe.Repositories
{
    // Interfaz para CRUD de empleados
    public interface IEmpleadoRepository
    {
        List<Empleado> GetAll();
        Empleado? GetById(int id);
        Empleado? GetByCodigo(string codigo);
        void Add(Empleado e);
        void Update(Empleado e);
        void Delete(int id);
    }
}
