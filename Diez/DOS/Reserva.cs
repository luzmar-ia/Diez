using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.DOS
{
    public class Reserva
    {
        public int Id { get; private set; }
        public int ClienteId { get; private set; }
        public DateTime FechaInicio { get; private set; }
        public DateTime FechaFin { get; private set; }
        public bool EstaCancelada { get; set; } = false;
        public bool CheckInRealizado { get; set; } = false;
        public bool CheckOutRealizado { get; set; } = false;
        public List<int> HabitacionesReservadas { get; private set; } = new List<int>();

        public Reserva(int id, int clienteId, DateTime inicio, DateTime fin, List<int> habitaciones)
        {
            Id = id;
            ClienteId = clienteId;
            FechaInicio = inicio.Date; 
            FechaFin = fin.Date;     
            HabitacionesReservadas = habitaciones;
        }
    }
}
