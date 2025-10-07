using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.OCHO
{
    [Serializable]

    public class Platillo
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int TiempoPreparacion { get; set; }

        public override string ToString()
        {
            return $"{Nombre} - ${Precio} ({TiempoPreparacion} min)";
        }
    }
}
