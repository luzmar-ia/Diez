using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.DIEZ
{
    public class Leccion
    {
        public string Titulo { get; set; }
        public double Duracion { get; set; } // en minutos
        public string MaterialComplementario { get; set; }

        public Leccion(string titulo, double duracion, string material)
        {
            Titulo = titulo;
            Duracion = duracion;
            MaterialComplementario = material;
        }
    }
}
