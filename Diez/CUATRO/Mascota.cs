using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.CUATRO
{
    public class Mascota
    {
        public string Nombre { get; set; }
        public string Especie { get; set; }
        public string Raza { get; set; }
        public int Edad { get; set; }
        public string NombreDueño { get; set; }
        public string TelefonoDueño { get; set; }

        public List<Consulta> HistorialClinico { get; set; }

        public Mascota()
        {
            HistorialClinico = new List<Consulta>();
        }

        public override string ToString()
        {
            return $"{Nombre} ({Especie} - {Raza})";
        }
    }
}

