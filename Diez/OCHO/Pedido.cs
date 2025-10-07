using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.OCHO
{
    [Serializable]

    public class Pedido
    {
        public int Numero { get; set; }
        public string Mesero { get; set; }
        public bool Cerrado { get; set; }
        public List<Platillo> Platillos { get; set; }

        public Pedido()
        {
            Platillos = new List<Platillo>();
        }

        public decimal CalcularSubtotal()
        {
            return Platillos.Sum(p => p.Precio);
        }

        public decimal CalcularIVA()
        {
            return CalcularSubtotal() * 0.16m;
        }

        public decimal CalcularTotal()
        {
            return CalcularSubtotal() + CalcularIVA();
        }

        public override string ToString()
        {
            return $"Pedido #{Numero} - Mesero: {Mesero} - {(Cerrado ? "Cerrado" : "Abierto")}";
        }
    }
}
