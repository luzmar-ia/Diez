using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.UNO
{
    public class Nivel
    {
        public string Nombre { get; private set; }
        public int Capacidad_Maxima { get; private set; }
        public int Espacios_Ocupados { get; set; }
        public int Espacios_Disponibles => Capacidad_Maxima - Espacios_Ocupados;
        public bool EstaLleno => Espacios_Ocupados >= Capacidad_Maxima;

        public Nivel(string nombre, int capacidad)
        {
            Nombre = nombre;
            Capacidad_Maxima = capacidad;
            Espacios_Ocupados = 0;
        }
        public override string ToString()
        {
            return $"📌 {Nombre} | Libres: {Espacios_Disponibles}/{Capacidad_Maxima}";
        }
    }
}
