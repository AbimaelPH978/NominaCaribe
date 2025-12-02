
using System;
using System.IO;
using NominaCaribe.Data;
using NominaCaribe.Models;
using NominaCaribe.Repositories;

namespace NominaCaribe
{
    static class Program
    {
        // Constantes para tasas de deduccion
        const decimal TasaAFP = 0.0287m;
        const decimal TasaARS = 0.0304m;

        static void Main(string[] args)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

    
    string projectDir = Path.GetFullPath(Path.Combine(baseDir, @"C:\Users\User\NuevoProyecto\NominaCaribe\bin\Debug\net9.0\nomina_caribe.db"));

    // Construir ruta absoluta al archivo nomina_caribe.db en la carpeta del proyecto
    string dbPath = Path.Combine(projectDir, "nomina_caribe.db");

    // Solo para que puedas ver en consola que archivo esta usando
    Console.WriteLine("Usando base de datos en: " + dbPath);
            // Cadena de conexion a SQLite
            string connectionString = "Data Source=nomina_caribe.db";

            // Inicializar base de datos (crea tablas si no existen)
            DatabaseInitializer.Initialize(connectionString);

            // Crear repositorios
            IEmpleadoRepository empleadoRepo = new EmpleadoRepositorySqlite(connectionString);
            INominaRepository nominaRepo = new NominaRepositorySqlite(connectionString);

            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== Nomina Servicios Corporativos Caribe SRL ===");
                Console.WriteLine("1. Gestion de empleados");
                Console.WriteLine("2. Registrar nomina mensual");
                Console.WriteLine("3. Ver reporte mensual");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opcion: ");
                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        MenuEmpleados(empleadoRepo);
                        break;
                    case "2":
                        RegistrarNomina(empleadoRepo, nominaRepo);
                        break;
                    case "3":
                        VerReporteMensual(nominaRepo);
                        break;
                    case "0":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opcion invalida. Presione una tecla...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Menu de empleados
        static void MenuEmpleados(IEmpleadoRepository repo)
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== Gestion de Empleados ===");
                Console.WriteLine("1. Agregar empleado");
                Console.WriteLine("2. Editar empleado");
                Console.WriteLine("3. Eliminar empleado");
                Console.WriteLine("4. Listar empleados");
                Console.WriteLine("0. Volver");
                Console.Write("Seleccione una opcion: ");
                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AgregarEmpleado(repo);
                        break;
                    case "2":
                        EditarEmpleado(repo);
                        break;
                    case "3":
                        EliminarEmpleado(repo);
                        break;
                    case "4":
                        ListarEmpleados(repo);
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opcion invalida. Presione una tecla...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Agregar empleado
        static void AgregarEmpleado(IEmpleadoRepository repo)
        {
            Console.Clear();
            Console.WriteLine("=== Agregar Empleado ===");

            Console.Write("Codigo: ");
            string codigo = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(codigo))
            {
                Console.WriteLine("Codigo no puede ser vacio.");
                Console.ReadKey();
                return;
            }

            if (repo.GetByCodigo(codigo) != null)
            {
                Console.WriteLine("Ya existe un empleado con ese codigo.");
                Console.ReadKey();
                return;
            }

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("Nombre no puede ser vacio.");
                Console.ReadKey();
                return;
            }

            Console.Write("Departamento: ");
            string departamento = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(departamento))
            {
                Console.WriteLine("Departamento no puede ser vacio.");
                Console.ReadKey();
                return;
            }

            Console.Write("Salario base: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal salarioBase) || salarioBase <= 0)
            {
                Console.WriteLine("Salario base invalido.");
                Console.ReadKey();
                return;
            }

            var empleado = new Empleado
            {
                Codigo = codigo,
                Nombre = nombre,
                Departamento = departamento,
                SalarioBase = salarioBase
            };

            try
            {
                repo.Add(empleado);
                Console.WriteLine("Empleado agregado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al guardar empleado: " + ex.Message);
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        // Editar empleado
        static void EditarEmpleado(IEmpleadoRepository repo)
        {
            Console.Clear();
            Console.WriteLine("=== Editar Empleado ===");

            Console.Write("Id del empleado: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Id invalido.");
                Console.ReadKey();
                return;
            }

            var empleado = repo.GetById(id);
            if (empleado == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Codigo actual: {empleado.Codigo}");
            Console.Write("Nuevo codigo (dejar vacio para mantener): ");
            string nuevoCodigo = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(nuevoCodigo))
            {
                var otro = repo.GetByCodigo(nuevoCodigo);
                if (otro != null && otro.Id != empleado.Id)
                {
                    Console.WriteLine("Ya existe otro empleado con ese codigo.");
                    Console.ReadKey();
                    return;
                }
                empleado.Codigo = nuevoCodigo;
            }

            Console.WriteLine($"Nombre actual: {empleado.Nombre}");
            Console.Write("Nuevo nombre (dejar vacio para mantener): ");
            string nuevoNombre = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                empleado.Nombre = nuevoNombre;
            }

            Console.WriteLine($"Departamento actual: {empleado.Departamento}");
            Console.Write("Nuevo departamento (dejar vacio para mantener): ");
            string nuevoDepartamento = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(nuevoDepartamento))
            {
                empleado.Departamento = nuevoDepartamento;
            }

            Console.WriteLine($"Salario base actual: {empleado.SalarioBase}");
            Console.Write("Nuevo salario base (dejar vacio para mantener): ");
            string? textoSalario = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(textoSalario))
            {
                if (!decimal.TryParse(textoSalario, out decimal nuevoSalario) || nuevoSalario <= 0)
                {
                    Console.WriteLine("Salario invalido.");
                    Console.ReadKey();
                    return;
                }
                empleado.SalarioBase = nuevoSalario;
            }

            try
            {
                repo.Update(empleado);
                Console.WriteLine("Empleado actualizado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar empleado: " + ex.Message);
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        // Eliminar empleado
        static void EliminarEmpleado(IEmpleadoRepository repo)
        {
            Console.Clear();
            Console.WriteLine("=== Eliminar Empleado ===");

            Console.Write("Id del empleado: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Id invalido.");
                Console.ReadKey();
                return;
            }

            var empleado = repo.GetById(id);
            if (empleado == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                Console.ReadKey();
                return;
            }

            Console.Write($"Confirma eliminar al empleado {empleado.Nombre}? (s/n): ");
            string? resp = Console.ReadLine();
            if (resp?.ToLower() == "s")
            {
                try
                {
                    repo.Delete(id);
                    Console.WriteLine("Empleado eliminado.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al eliminar empleado: " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("Operacion cancelada.");
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        // Listar empleados
        static void ListarEmpleados(IEmpleadoRepository repo)
        {
            Console.Clear();
            Console.WriteLine("=== Lista de Empleados ===");

            var lista = repo.GetAll();
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
            }
            else
            {
                foreach (var e in lista)
                {
                    Console.WriteLine($"Id: {e.Id} | Codigo: {e.Codigo} | Nombre: {e.Nombre} | Depto: {e.Departamento} | Salario base: {e.SalarioBase}");
                }
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        // Registrar nomina para un empleado
        static void RegistrarNomina(IEmpleadoRepository empleadoRepo, INominaRepository nominaRepo)
        {
            Console.Clear();
            Console.WriteLine("=== Registrar Nomina Mensual ===");

            Console.Write("Id del empleado: ");
            if (!int.TryParse(Console.ReadLine(), out int idEmpleado))
            {
                Console.WriteLine("Id invalido.");
                Console.ReadKey();
                return;
            }

            var empleado = empleadoRepo.GetById(idEmpleado);
            if (empleado == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                Console.ReadKey();
                return;
            }

            Console.Write("Mes (1-12): ");
            if (!int.TryParse(Console.ReadLine(), out int mes) || mes < 1 || mes > 12)
            {
                Console.WriteLine("Mes invalido.");
                Console.ReadKey();
                return;
            }

            Console.Write("Anio: ");
            if (!int.TryParse(Console.ReadLine(), out int anio) || anio <= 0)
            {
                Console.WriteLine("Anio invalido.");
                Console.ReadKey();
                return;
            }

            decimal salarioBruto = empleado.SalarioBase;
            decimal montoAFP = salarioBruto * TasaAFP;
            decimal montoARS = salarioBruto * TasaARS;
            decimal salarioNeto = salarioBruto - (montoAFP + montoARS);

            var nomina = new Nomina
            {
                EmpleadoId = empleado.Id,
                Mes = mes,
                Anio = anio,
                SalarioBruto = salarioBruto,
                MontoAFP = montoAFP,
                MontoARS = montoARS,
                SalarioNeto = salarioNeto
            };

            try
            {
                nominaRepo.Add(nomina);
                Console.WriteLine("Nomina registrada correctamente.");
                Console.WriteLine($"Empleado: {empleado.Nombre}");
                Console.WriteLine($"Salario bruto: {salarioBruto}");
                Console.WriteLine($"AFP ({TasaAFP * 100}%): {montoAFP}");
                Console.WriteLine($"ARS ({TasaARS * 100}%): {montoARS}");
                Console.WriteLine($"Salario neto: {salarioNeto}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al registrar nomina: " + ex.Message);
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        // Reporte mensual + exportar a CSV
        static void VerReporteMensual(INominaRepository nominaRepo)
        {
            Console.Clear();
            Console.WriteLine("=== Reporte Mensual de Nomina ===");

            Console.Write("Mes (1-12): ");
            if (!int.TryParse(Console.ReadLine(), out int mes) || mes < 1 || mes > 12)
            {
                Console.WriteLine("Mes invalido.");
                Console.ReadKey();
                return;
            }

            Console.Write("Anio: ");
            if (!int.TryParse(Console.ReadLine(), out int anio) || anio <= 0)
            {
                Console.WriteLine("Anio invalido.");
                Console.ReadKey();
                return;
            }

            var lista = nominaRepo.GetByMesAnio(mes, anio);
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay registros de nomina para ese periodo.");
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Nomina del mes {mes} del anio {anio}");
            Console.WriteLine("-------------------------------------------------------");
            foreach (var item in lista)
            {
                var n = item.nomina;
                var e = item.empleado;
                Console.WriteLine($"Empleado: {e.Codigo} - {e.Nombre}");
                Console.WriteLine($"Salario bruto: {n.SalarioBruto}");
                Console.WriteLine($"AFP: {n.MontoAFP}");
                Console.WriteLine($"ARS: {n.MontoARS}");
                Console.WriteLine($"Salario neto: {n.SalarioNeto}");
                Console.WriteLine("-------------------------------------------------------");
            }

            decimal total = nominaRepo.GetTotalPagado(mes, anio);
            Console.WriteLine($"Total pagado por la empresa: {total}");

            // Preguntar si quiere exportar a CSV
            Console.Write("Desea exportar el reporte a CSV? (s/n): ");
            string? resp = Console.ReadLine();
            if (resp?.ToLower() == "s")
            {
                ExportarReporteCsv(lista, mes, anio, total);
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        // Exporta el reporte a archivo CSV simple
        static void ExportarReporteCsv(
            System.Collections.Generic.List<(Nomina nomina, Empleado empleado)> lista,
            int mes,
            int anio,
            decimal total
        )
        {
            // Nombre de archivo
            string fileName = $"reporte_nomina_{mes}_{anio}.csv";

            try
            {
                using var writer = new StreamWriter(fileName);
                // Encabezados
                writer.WriteLine("Codigo,Nombre,SalarioBruto,AFP,ARS,SalarioNeto");

                // Filas
                foreach (var item in lista)
                {
                    var n = item.nomina;
                    var e = item.empleado;

                    // Nota: para evitar problemas con comas en nombres se podria usar comillas
                    writer.WriteLine($"{e.Codigo},{e.Nombre},{n.SalarioBruto},{n.MontoAFP},{n.MontoARS},{n.SalarioNeto}");
                }

                // Linea de total
                writer.WriteLine($",,,,Total,{total}");

                Console.WriteLine($"Reporte exportado a: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al exportar CSV: " + ex.Message);
            }
        }
    }
}
