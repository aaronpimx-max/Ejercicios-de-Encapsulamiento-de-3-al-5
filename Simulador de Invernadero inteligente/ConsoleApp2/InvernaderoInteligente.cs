using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class InvernaderoInteligente
    {
        private string _nombreSector;
        private int _temperaturaActual;
        private int _humedadSuelo;
        private bool SistemaRiegoActivo;
        private bool _calefaccionActiva;
        private string _tipoCultivo;
        public string Nombre
        {
            get
            {
                return _nombreSector;
            }
            set
            {
                _nombreSector = value;
            }
        }
        public int Temperatura
        {
            get
            {
                return _temperaturaActual;
            }
            set
            {
                _temperaturaActual = value;
            }
        }
        public int humedad
        {
            get
            {
                return _humedadSuelo;
            }
            set
            {
                _humedadSuelo = value;
            }
        }
        public string Cultivo
        {
            get
            {
                return _tipoCultivo;
            }
            set
            {
                _tipoCultivo = value;
            }
        }
        public string REPORTE_ESTADO
        {
            get
            {
                string alerta = "Parametros normales";
                if (Cultivo == "Tropical")
                {
                    if (humedad < 60)
                    {
                        alerta = "Baja humedad";
                    }
                    else if (Temperatura < 20 || Temperatura > 28)
                    {
                        alerta = "Tempreatura incorrecta";
                    }
                }
                else if (Cultivo == "Desertico")
                {
                    if (humedad > 20)
                    {
                        alerta = "Humedad EXCESIVA";
                    }
                    else if (Temperatura < 25 || Temperatura > 35)
                    {
                        alerta = "Temperatura incorrecta";
                    }
                }
                return "Sector.." + Nombre + "-CULTIVO" + Cultivo + "-ALERTA" + alerta;
            }
        }
        public InvernaderoInteligente(string nombreSector, int temperatura, int humedad, string tipoCultivo)
        {
            this._nombreSector = nombreSector.ToUpper();
            this._temperaturaActual = temperatura;
            this._humedadSuelo = humedad;
            SistemaRiegoActivo = false;
            _calefaccionActiva = false;
            this._tipoCultivo = tipoCultivo.ToUpper();
        }
        public void SimularClima()
        {
            humedad -= 5;
            Temperatura += 1;

            if (humedad < 0)
            {
                humedad = 0;
            }
        }
        public void SimularClima(int _humedad, int _temperatura)
        {
            humedad = _humedad;
            Temperatura = _temperatura;

            if (humedad > 100)
            {
                humedad = 100;
            }
            if (humedad < 0)
            {
                humedad = 0;
            }


        }
        public void ControlAutomatico()
        {
            if (Cultivo == "TROPICAL")
            {
                if (humedad < 60)
                {
                    SistemaRiegoActivo = true;
                }
                else
                {
                    SistemaRiegoActivo = false;
                }

                if (Temperatura < 20)
                {
                    _calefaccionActiva = true;
                }
                else
                {
                    _calefaccionActiva = false;
                }
            }

            else if (Cultivo == "DESERTICO")
            {
                if (humedad > 20)
                {
                    SistemaRiegoActivo = false;
                }

                if (Temperatura < 25)
                {
                    _calefaccionActiva = true;
                }
                else
                {
                    _calefaccionActiva = false;
                }
            }

            if (humedad == 100)
            {
                SistemaRiegoActivo = false;
            }

            if (Temperatura > 45)
            {
                _calefaccionActiva = false;
            }
        }
        public void MostrarEstado()
        {
            Console.WriteLine(REPORTE_ESTADO);
            Console.WriteLine();

            Console.WriteLine("Temperatura: " + Temperatura + "°C");
            Console.WriteLine("Humedad: " + humedad + "%");

            if (SistemaRiegoActivo)
            {
                Console.WriteLine("Riego: ACTIVO");
            }
            else
            {
                Console.WriteLine("Riego: INACTIVO");
            }

            if (_calefaccionActiva)
            {
                Console.WriteLine("Calefaccion: ACTIVA");
            }
            else
            {
                Console.WriteLine("Calefaccion: INACTIVA");
            }
        }
    }

}

