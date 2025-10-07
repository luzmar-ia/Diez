using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.QUINTO
{
    public class Mercancia
    {
        public List<Categoria> Categorias { get; set; }

        public Mercancia()
        {
            Categorias = new List<Categoria>
            {
                new Categoria("Herramientas"),
                new Categoria("Pintura"),
                new Categoria("Eléctricos")
            };
        }

        public void RegistrarEntrada(string categoria, Producto p)
        {
            var cat = Categorias.FirstOrDefault(c => c.Nombre == categoria);
            if (cat != null)
                cat.Productos.Add(p);
        }

        public bool RegistrarVenta(string codigo, int cantidad)
        {
            foreach (var cat in Categorias)
            {
                var prod = cat.Productos.FirstOrDefault(p => p.Codigo == codigo);
                if (prod != null && prod.Cantidad >= cantidad)
                {
                    prod.Cantidad -= cantidad;
                    return true;
                }
            }
            return false;
        }

        public decimal CalcularValorInventario()
        {
            return Categorias.Sum(c => c.Productos.Sum(p => p.ValorTotal));
        }

        public List<Producto> ObtenerProductos()
        {
            return Categorias.SelectMany(c => c.Productos).ToList();
        }
    }
}
