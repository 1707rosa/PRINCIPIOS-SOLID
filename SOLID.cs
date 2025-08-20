using System;

namespace Principios.SOLID
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Seleccione el tipo de notificación:");
            Console.WriteLine("1. Email");
            Console.WriteLine("2. SMS");

            string opcion = Console.ReadLine();

            Console.Write("Ingrese el mensaje: ");
            string mensaje = Console.ReadLine();

            INotificador notificador = opcion == "1" ? new EmailNotificador() : new SMSNotificador();
            notificador.Enviar(mensaje);

            var logger = new Logger();
            logger.Registrar($"Notificación enviada: {mensaje}");
        }
    }

    interface INotificador
    {
        void Enviar(string mensaje);
    }

    class EmailNotificador : INotificador
    {
        public void Enviar(string mensaje)
        {
            Console.WriteLine($"Enviando Email: {mensaje}");
        }
    }

    class SMSNotificador : INotificador
    {
        public void Enviar(string mensaje)
        {
            Console.WriteLine($"Enviando SMS: {mensaje}");
        }
    }

    class Logger
    {
        public void Registrar(string log)
        {
            Console.WriteLine($"[LOG] {log}");
        }
    }
}
