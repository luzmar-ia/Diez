using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.QUINTO
{
    public class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Minimo { get; set; }

        public decimal ValorTotal => Cantidad * PrecioUnitario;

        public Producto(string codigo, string nombre, int cantidad, decimal precio, int minimo)
        {
            Codigo = codigo;
            Nombre = nombre;
            Cantidad = cantidad;
            PrecioUnitario = precio;
            Minimo = minimo;
        }

        public bool EnStockMinimo()
        {
            return Cantidad <= Minimo;
        }
    }
}
