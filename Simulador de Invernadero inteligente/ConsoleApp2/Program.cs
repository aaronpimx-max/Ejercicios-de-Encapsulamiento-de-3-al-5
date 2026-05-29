using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese nombre del sector: ");
            string sector = Console.ReadLine();

            Console.Write("Ingrese temperatura inicial: ");
            int temperatura = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese humedad inicial: ");
            int humedad = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese tipo de cultivo (TROPICAL/DESERTICO): ");
            string cultivo = Console.ReadLine();

            InvernaderoInteligente inv = new InvernaderoInteligente(sector, temperatura, humedad, cultivo);

            int opcion = 0;

            while (opcion != 5)
            {
                Console.Clear();

                inv.MostrarEstado();

                Console.WriteLine();
                Console.WriteLine("1 - Simular paso del tiempo");
                Console.WriteLine("2 - Modificar clima");
                Console.WriteLine("3 - Ejecutar control automatico");
                Console.WriteLine("4 - Mostrar estado");
                Console.WriteLine("5 - Salir");
                Console.WriteLine();

                Console.Write("Opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        inv.SimularClima();
                        break;

                    case 2:
                        Console.Write("Nueva humedad: ");
                        int nuevaHumedad = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Nueva temperatura: ");
                        int nuevaTemperatura = Convert.ToInt32(Console.ReadLine());

                        inv.SimularClima(nuevaHumedad, nuevaTemperatura);
                        break;

                    case 3:
                        inv.ControlAutomatico();
                        break;

                    case 4:
                        inv.MostrarEstado();
                        Console.ReadKey();
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");

            }
        }
    }
}
