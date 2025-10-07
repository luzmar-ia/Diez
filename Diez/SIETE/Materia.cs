using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.SIETE
{
    public class Materia
    {
        public string Nombre { get; set; }
        public List<Alumno> Alumnos { get; set; }

        public Materia(string nombre)
        {
            Nombre = nombre;
            Alumnos = new List<Alumno>();
        }

        public List<Alumno> ObtenerMejoresPromedios()
        {
            return Alumnos
                .OrderByDescending(a => a.CalcularPromedio(Nombre))
                .Take(3)
                .ToList();
        }
    }
}
