using System;
using System.Collections.Generic;

namespace Principios.YAGNI
{
    class Program
    {
        static List<Producto> productos = new List<Producto>();
        static int contadorId = 1;

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\nSeleccione una opción:");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Eliminar producto");
                Console.WriteLine("3. Salir");

                string opcion = Console.ReadLine();

                if (opcion == "1") AgregarProducto();
                else if (opcion == "2") EliminarProducto();
                else if (opcion == "3") break;
            }
        }

        static void AgregarProducto()
        {
            Console.Write("Ingrese el nombre del producto: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese el precio: ");
            decimal precio = decimal.Parse(Console.ReadLine());

            productos.Add(new Producto { Id = contadorId++, Nombre = nombre, Precio = precio });
            Console.WriteLine($"Producto '{nombre}' agregado con éxito.");
        }

        static void EliminarProducto()
        {
            Console.Write("Ingrese el ID del producto a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            var producto = productos.Find(p => p.Id == id);
            if (producto != null)
            {
                productos.Remove(producto);
                Console.WriteLine($"Producto '{producto.Nombre}' eliminado.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
    }

    class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}
