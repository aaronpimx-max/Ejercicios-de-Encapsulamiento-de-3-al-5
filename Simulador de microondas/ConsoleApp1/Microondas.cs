using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class Microondas
    {
        //Atributos
        private int _potencia;
        private int _tiempoSegundos;
        private bool _puertaAbierta;
        private bool _enFuncionamiento;

        //Propiedades
        public int Potencia
        {
            get { return _potencia; }
            set { _potencia = value; }
        }
        public int TiempoSegundos
        {
            get { return _tiempoSegundos; }
            set { _tiempoSegundos = value; }
        }

        //Propiedad solo lectura
        public string PANTALLA_TIEMPO
        {
            get
            {
                int minutos = TiempoSegundos / 60; // Divide los segundos en minutos
                int segundos = TiempoSegundos % 60; // Convierte el resto en segundos

                return minutos.ToString("00") + ":" + segundos.ToString("00");
            }
        }
        //Constructor
        public Microondas(int potencia)
        {
            Potencia = potencia;
            TiempoSegundos = 0;
            _puertaAbierta = false;
            _enFuncionamiento = false;
        }

        //Métodos

        // Agregar tiempo sin parámetro
        public void AgregarTiempo()
        {
            AgregarTiempo(30);
        }
        // Agregar tiempo con parámetro
        public void AgregarTiempo(int segundos)
        {
            if (TiempoSegundos + segundos <= 3600)
            {
                TiempoSegundos += segundos;
            }
            else
            {
                TiempoSegundos = 3600;
            }
        }

        // Iniciar microondas
        public void Iniciar()
        {
            if (_puertaAbierta)
            {
                Console.WriteLine("No se puede iniciar con la puerta abierta.");
                return;
            }

            if (TiempoSegundos == 0)
            {
                Console.WriteLine("Debe agregar tiempo.");
                return;
            }

            _enFuncionamiento = true;
        }
        // Detener microondas
        public void Detener()
        {
            if (_enFuncionamiento)
            {
                _enFuncionamiento = false;
            }
            else
            {
                TiempoSegundos = 0;
            }
        }
        // Abrir / cerrar puerta
        public void AbrirCerrarPuerta()
        {
            _puertaAbierta = !_puertaAbierta;

            if (_puertaAbierta && _enFuncionamiento)
            {
                _enFuncionamiento = false;
            }
        }

        public void MostrarEstado()
        {
            Console.WriteLine("Microondas Digital");
            Console.WriteLine();

            if (_puertaAbierta)
            {
                Console.WriteLine("Puerta: Abierta");
            }
            else
            {
                Console.WriteLine("Puerta: Cerrada");
            }

            Console.WriteLine("Potencia: " + Potencia);

            Console.WriteLine("Tiempo: " + PANTALLA_TIEMPO);

            if (_enFuncionamiento)
            {
                Console.WriteLine("Estado: Funcionando");
            }
            else
            {
                Console.WriteLine("Estado: Detenido");
            }


        }

    }
}
