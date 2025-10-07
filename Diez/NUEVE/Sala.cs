using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.NUEVE
{
    public class Sala
    {
        public int Numero { get; set; }
        public int Capacidad { get; set; }

        public Sala(int numero, int capacidad)
        {
            Numero = numero;
            Capacidad = capacidad;
        }

        public override string ToString()
        {
            return $"Sala {Numero} - Capacidad: {Capacidad}";
        }
    }
}
