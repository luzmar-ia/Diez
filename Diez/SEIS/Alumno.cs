using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.SEIS
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public string Matricula { get; set; }

        public List<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

        public Alumno(string nombre, string matricula)
        {
            Nombre = nombre;
            Matricula = matricula;
        }

        public bool PuedePrestar()
        {
            return Prestamos.Count(p => p.Estado == "Activo") < 3;
        }
    }
}
