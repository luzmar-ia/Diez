using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.SEIS
{
    public class Prestamo
    {
        public Alumno Alumno { get; set; }
        public Libro Libro { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string Estado { get; set; }

        public Prestamo(Alumno alumno, Libro libro, DateTime inicio, DateTime devolucion)
        {
            Alumno = alumno;
            Libro = libro;
            FechaInicio = inicio;
            FechaDevolucion = devolucion;
            Estado = "Activo";
        }

        public double CalcularMulta()
        {
            if (DateTime.Now > FechaDevolucion && Estado == "Activo")
            {
                TimeSpan retraso = DateTime.Now - FechaDevolucion;
                return retraso.Days * 10.0;
            }
            return 0;
        }
    }
}
