using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.NUEVE
{
    public class Boleto
    {
        public string Asiento { get; set; }
        public decimal Precio { get; set; }
        public bool Vendido { get; set; }

        public Boleto(string asiento, decimal precio)
        {
            Asiento = asiento;
            Precio = precio;
            Vendido = false;
        }

        public override string ToString()
        {
            return $"Asiento: {Asiento} - {(Vendido ? "Vendido" : "Libre")}";
        }
    }
}
