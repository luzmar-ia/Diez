using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.QUINTO
{
    public class Categoria
    {
        public string Nombre { get; set; }
        public List<Producto> Productos { get; set; }

        public Categoria(string nombre)
        {
            Nombre = nombre;
            Productos = new List<Producto>();
        }
    }
}
