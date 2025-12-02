
using System.Collections.Generic;
using NominaCaribe.Models;

namespace NominaCaribe.Repositories
{
    // Interfaz para operaciones de nomina
    public interface INominaRepository
    {
        void Add(Nomina n);
        List<(Nomina nomina, Empleado empleado)> GetByMesAnio(int mes, int anio);
        decimal GetTotalPagado(int mes, int anio);
    }
}
