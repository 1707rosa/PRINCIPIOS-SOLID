using System;
using System.Linq;

namespace Principios.KISS
{
    class Program
    {
        static void Main()
        {
            Console.Write("Ingrese los precios de los platos (separados por comas): ");
            var precios = Console.ReadLine()
                                .Split(',')
                                .Select(p => decimal.Parse(p.Trim()))
                                .ToList();

            decimal subtotal = precios.Sum();

            Console.Write("¿Desea agregar una propina personalizada? (s/n): ");
            string opcion = Console.ReadLine().ToLower();

            decimal propina = opcion == "s"
                ? decimal.Parse(Console.ReadLine() ?? "0")
                : subtotal * 0.10m;

            decimal total = subtotal + propina;

            Console.WriteLine($"Total a pagar: {total}");
        }
    }
}
