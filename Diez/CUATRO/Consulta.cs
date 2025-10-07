using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.CUATRO
{
    public class Consulta
    {
        public DateTime Fecha { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public bool Pagada { get; set; }
        public List<Receta> Recetas { get; set; }

        public Consulta()
        {
            Recetas = new List<Receta>();
        }
    }

    public class Receta
    {
        public string Medicamento { get; set; }
        public string Dosis { get; set; }
        public string Duracion { get; set; }
    }
}
