
namespace NominaCaribe.Models
{
    // Modelo de empleado
    public class Empleado
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Departamento { get; set; } = "";
        public decimal SalarioBase { get; set; }
    }
}
