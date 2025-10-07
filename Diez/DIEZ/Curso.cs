using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.DIEZ
{
    public class Curso
    {
        public string Titulo { get; set; }
        public string Instructor { get; set; }
        public List<Leccion> Lecciones { get; set; }
        public double Precio { get; set; }

        public Curso(string titulo, string instructor, double precio)
        {
            Titulo = titulo;
            Instructor = instructor;
            Precio = precio;
            Lecciones = new List<Leccion>();
        }

        public void AgregarLeccion(Leccion l)
        {
            Lecciones.Add(l);
        }

        public double DuracionTotal()
        {
            double total = 0;
            foreach (var l in Lecciones)
                total += l.Duracion;
            return total;
        }
    }
}
