using System;

namespace Principios.DRY
{
    class Program
    {
        static void Main()
        {
            Console.Write("Seleccione el tipo de empleado (1: Tiempo completo, 2: Medio tiempo): ");
            int tipo = int.Parse(Console.ReadLine());

            decimal salarioBruto = 0;

            if (tipo == 1)
            {
                Console.Write("Ingrese el salario base: ");
                salarioBruto = decimal.Parse(Console.ReadLine());
            }
            else if (tipo == 2)
            {
                Console.Write("Ingrese el sueldo por hora: ");
                decimal porHora = decimal.Parse(Console.ReadLine());
                Console.Write("Ingrese las horas trabajadas: ");
                int horas = int.Parse(Console.ReadLine());
                salarioBruto = porHora * horas;
            }

            decimal salarioNeto = CalcularSalario(salarioBruto);
            Console.WriteLine($"Salario neto después de impuestos y bono: {salarioNeto}");
        }

        static decimal CalcularSalario(decimal bruto)
        {
            decimal impuestos = bruto * 0.18m;
            decimal bono = bruto * 0.05m;
            return bruto - impuestos + bono;
        }
    }
}
