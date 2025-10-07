using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.DOS
{
    public enum TipoHabitacion { Sencilla, Doble, Suite }
    public enum EstadoHabitacion { Disponible, Ocupada, Mantenimiento }
   
    public class Habitacion
    {
        public int Numero { get; private set; }
        public TipoHabitacion Tipo { get; private set; }
        public decimal PrecioNoche { get; private set; }
        public EstadoHabitacion Estado { get; set; } = EstadoHabitacion.Disponible;
        public int? ReservaIdActual { get; set; }

        public Habitacion(int numero, TipoHabitacion tipo, decimal precio)
        {
            Numero = numero;
            Tipo = tipo;
            PrecioNoche = precio;
        }

        public override string ToString()
        {
            return $"HABITACIÓN: {Numero} ({Tipo}) - PRECIO: {PrecioNoche:C2} - ESTADO: {Estado}";
        }
    }
}
