
namespace NominaCaribe.Models
{
    // Modelo de nomina o pago
    public class Nomina
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public int Mes { get; set; }
        public int Anio { get; set; }
        public decimal SalarioBruto { get; set; }
        public decimal MontoAFP { get; set; }
        public decimal MontoARS { get; set; }
        public decimal SalarioNeto { get; set; }
    }
}
