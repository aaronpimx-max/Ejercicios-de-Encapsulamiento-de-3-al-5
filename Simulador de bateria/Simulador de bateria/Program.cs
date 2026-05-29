using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulador_de_bateria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese porcentaje de bateria inicial: ");
            int carga = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese salud de bateria: ");
            int salud = Convert.ToInt32(Console.ReadLine());

            Bateria bateria = new Bateria(carga, salud);

            int opcion = 0;

            while (opcion != 6)
            {
                Console.Clear();

                bateria.MostrarEstado();

                Console.WriteLine();
                Console.WriteLine("1 - Conectar/Desconectar cargador");
                Console.WriteLine("2 - Consumir energia en reposo");
                Console.WriteLine("3 - Abrir app pesada");
                Console.WriteLine("4 - Simular carga");
                Console.WriteLine("5 - Mostrar estado");
                Console.WriteLine("6 - Salir");
                Console.WriteLine();

                Console.Write("Opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        bateria.AlternarCargador();
                        break;

                    case 2:
                        bateria.ConsumirEnergia();
                        break;

                    case 3:
                        Console.Write("Cuanta bateria consume la app?: ");
                        int consumo = Convert.ToInt32(Console.ReadLine());

                        bateria.ConsumirEnergia(consumo);
                        break;

                    case 4:
                        bateria.CicloDeCarga();
                        break;

                    case 5:
                        bateria.MostrarEstado();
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
