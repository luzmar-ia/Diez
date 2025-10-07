using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.SIETE
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public Dictionary<string, (double P1, double P2, double P3, double Final)> Calificaciones { get; set; }

        public Alumno(string nombre)
        {
            Nombre = nombre;
            Calificaciones = new Dictionary<string, (double, double, double, double)>();
        }

        public double CalcularPromedio(string materia)
        {
            if (Calificaciones.ContainsKey(materia))
            {
                var c = Calificaciones[materia];
                return (c.P1 + c.P2 + c.P3 + c.Final) / 4.0;
            }
            return 0;
        }

        public bool EstaAprobado(string materia)
        {
            return CalcularPromedio(materia) >= 70;
        }
    }
}
