using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese potencia (1 al 10): ");
            int potencia = Convert.ToInt32(Console.ReadLine());

            Microondas micro = new Microondas(potencia);

            int opcion = 0;

            while (opcion != 7)
            {
                Console.Clear();

                micro.MostrarEstado();

                Console.WriteLine();
                Console.WriteLine("1. Abrir/Cerrar puerta");
                Console.WriteLine("2. Agregar 30 segundos");
                Console.WriteLine("3. Agregar tiempo personalizado");
                Console.WriteLine("4. Iniciar");
                Console.WriteLine("5. Detener");
                Console.WriteLine("6. Mostrar estado");
                Console.WriteLine("7. Salir");
                Console.WriteLine();

                Console.Write("Opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        micro.AbrirCerrarPuerta();
                        break;

                    case 2:
                        micro.AgregarTiempo();
                        break;

                    case 3:
                        Console.Write("Ingrese segundos: ");
                        int segundos = Convert.ToInt32(Console.ReadLine());

                        micro.AgregarTiempo(segundos);
                        break;

                    case 4:
                        micro.Iniciar();
                        break;

                    case 5:
                        micro.Detener();
                        break;

                    case 6:
                        micro.MostrarEstado();
                        Console.ReadKey();
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }

        }
    }
}
