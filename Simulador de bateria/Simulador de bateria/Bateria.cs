using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulador_de_bateria
{
    public class Bateria
    {
        private int _porcentajeCarga;
        private int _saludBateria;
        private bool _conectadoCargador;
        private bool _modoAhorroEnergia;

        private int _cargaAcumulada;

        public int PorcentajeCarga
        {
            get { return _porcentajeCarga; }
            set { _porcentajeCarga = value; }
        }
        public int SaludBateria
        {
            get { return _saludBateria; }
            set { _saludBateria = value; }
        }
        public Bateria(int porcentajeCarga, int saludBateria)
        {
            this._porcentajeCarga = porcentajeCarga;
            this._saludBateria = saludBateria;

            _conectadoCargador = false;
            _modoAhorroEnergia = false;

            _cargaAcumulada = 0;
        }
        public void AlternarCargador()
        {
            _conectadoCargador = !_conectadoCargador;
        }

        public void ConsumirEnergia()
        {
            ConsumirEnergia(1);
        }
        public void ConsumirEnergia(int consumo)
        {
            if (_modoAhorroEnergia)
            {
                consumo = consumo / 2;

                if (consumo == 0)
                {
                    consumo = 1;
                }
            }

            PorcentajeCarga -= consumo;

            if (PorcentajeCarga < 0)
            {
                PorcentajeCarga = 0;
            }
            if (PorcentajeCarga < 20)
            {
                _modoAhorroEnergia = true;
            }
            if (PorcentajeCarga > 50)
            {
                _modoAhorroEnergia = false;
            }
        }

        public string ESTADO_TEXTO
        {
            get
            {
                string texto = "BATERIA: " + PorcentajeCarga + "%";

                if (_conectadoCargador)
                {
                    texto = "CARGANDO - " + texto;
                }

                return texto;
            }
        }
        public void CicloDeCarga()
        {
            if (_conectadoCargador)
            {
                if (PorcentajeCarga < _saludBateria)
                {
                    PorcentajeCarga++;

                    _cargaAcumulada++;
                }
                if (_cargaAcumulada >= 100)
                {
                    _saludBateria--;

                    _cargaAcumulada = 0;
                }
                if (PorcentajeCarga > 50)
                {
                    _modoAhorroEnergia = false;
                }
            }

        }
        public void MostrarEstado()
        {
            Console.WriteLine(ESTADO_TEXTO);

            Console.WriteLine("Salud bateria: " + SaludBateria + "%");

            if (_modoAhorroEnergia)
            {
                Console.WriteLine("Modo ahorro: ACTIVADO");
            }
            else
            {
                Console.WriteLine("Modo ahorro: DESACTIVADO");
            }

            if (_conectadoCargador)
            {
                Console.WriteLine("Cargador: CONECTADO");
            }
            else
            {
                Console.WriteLine("Cargador: DESCONECTADO");
            }
        }
    }
}