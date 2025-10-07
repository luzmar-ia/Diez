using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.DOS
{
    public class Hotel
    {
        public string Nombre { get; private set; } = "COSTA AZUL.";
        public List<Habitacion> Habitaciones { get; private set; } = new List<Habitacion>();
        private List<Reserva> Reservas { get; set; } = new List<Reserva>();
        private int ContadorReservas = 1;

        public Hotel()
        {
            InicializarHabitaciones();
        }

        private void InicializarHabitaciones()
        {
            for (int i = 1; i <= 20; i++)
            {
                TipoHabitacion tipo = TipoHabitacion.Sencilla;
                decimal precio = 0.00m;

                if (i <= 5) { tipo = TipoHabitacion.Sencilla; precio = 100.00m; }
                else if (i <= 15) { tipo = TipoHabitacion.Doble; precio = 200.00m; }
                else { tipo = TipoHabitacion.Suite; precio = 300.00m; }

                Habitaciones.Add(new Habitacion(i, tipo, precio));
            }
        }

        public string Reservar(Cliente cliente, List<int> habitacionesDeseadas, DateTime inicio, DateTime fin)
        {
            if (inicio >= fin || inicio < DateTime.Today.Date)
            {
                return "FECHAS INVALIDAS.";
            }

            var habitacionesLibres = Habitaciones.Where(h => h.Estado == EstadoHabitacion.Disponible);
            List<int> habitacionesReservar = new List<int>();

            foreach (int num in habitacionesDeseadas)
            {
                if (habitacionesLibres.Any(h => h.Numero == num))
                {
                    habitacionesReservar.Add(num);
                }
                else
                {
                    return $"HABITACIÓN {num} NO DISPONIBLE.";
                }
            }

            Reserva nuevaReserva = new Reserva(ContadorReservas, cliente.Id, inicio, fin, habitacionesReservar);

            foreach (int num in habitacionesReservar)
            {
                Habitacion hab = Habitaciones.First(h => h.Numero == num);
                hab.Estado = EstadoHabitacion.Ocupada;
                hab.ReservaIdActual = nuevaReserva.Id;
            }

            Reservas.Add(nuevaReserva);
            cliente.IdsReservas.Add(nuevaReserva.Id);
            ContadorReservas++;

            decimal costo = CalcularCostoTotal(nuevaReserva);
            return $"Reserva {nuevaReserva.Id} para {habitacionesReservar.Count}. Costo total: {costo:C2}";
        }

        public string RealizarCheckIn(int reservaId)
        {
            Reserva reserva = Reservas.FirstOrDefault(r => r.Id == reservaId);
            if (reserva == null) return "RESERVA NO ENCONTRADA.";
            if (reserva.EstaCancelada) return "RESERVA CANCELADA.";
            if (reserva.CheckInRealizado) return "CHECK-IN REALIZADO.";

            if (DateTime.Today.Date < reserva.FechaInicio) return "AÚN NO ES CHECK-IN.";

            reserva.CheckInRealizado = true;

            return $"Check-in de reserva {reservaId} registrado.";
        }

        public string RealizarCheckOut(int reservaId)
        {
            Reserva reserva = Reservas.FirstOrDefault(r => r.Id == reservaId);
            if (reserva == null) return "RESERVA NO ENCONTRADA.";
            if (!reserva.CheckInRealizado) return "NO SE REALIZO EL CHECK-IN.";
            if (reserva.CheckOutRealizado) return "CHECK-OUT YA REALIZADO.";

            reserva.CheckOutRealizado = true;

            foreach (int num in reserva.HabitacionesReservadas)
            {
                Habitacion hab = Habitaciones.First(h => h.Numero == num);
                hab.Estado = EstadoHabitacion.Disponible;
                hab.ReservaIdActual = null;
            }

            return $"Check-out de reserva {reservaId} completado. Habitaciones liberadas.";
        }

        public decimal CalcularCostoTotal(Reserva reserva)
        {
            int noches = (reserva.FechaFin - reserva.FechaInicio).Days;
            if (noches <= 0) return 0;

            decimal costoTotal = 0;
            foreach (int num in reserva.HabitacionesReservadas)
            {
                Habitacion hab = Habitaciones.First(h => h.Numero == num);
                costoTotal += hab.PrecioNoche * noches;
            }
            return costoTotal;
        }

        public string CancelarReserva(int reservaId)
        {
            Reserva reserva = Reservas.FirstOrDefault(r => r.Id == reservaId);
            if (reserva == null) return "RESERVA NO ENCONTRADA.";
            if (reserva.EstaCancelada) return "RESERVA YA CANCELADA.";

            if (reserva.FechaInicio <= DateTime.Today.Date)
            {
                return "NO SE PUDO CANCELAR. LA FECHA ES HOY O YA PASO.";
            }

            // 1. Marcar reserva como cancelada
            reserva.EstaCancelada = true;

            // 2. Liberar habitaciones (restablecer a Disponible)
            foreach (int num in reserva.HabitacionesReservadas)
            {
                Habitacion hab = Habitaciones.First(h => h.Numero == num);
                hab.Estado = EstadoHabitacion.Disponible;
                hab.ReservaIdActual = null;
            }

            return $"RESERVA {reservaId} CANCELADA.";
        }
    }
}
