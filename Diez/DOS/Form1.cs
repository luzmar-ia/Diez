using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.DOS
{
    public partial class Form1 : Form
    {
        private Hotel hotelCostaAzul = new Hotel();
        public Hotel HotelInstance => hotelCostaAzul;

        private List<Cliente> listaClientes = new List<Cliente>();
        private int contadorClientes = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        public int ObtenerSiguienteClienteId()
        {
            return contadorClientes++;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = hotelCostaAzul.Nombre + " - Sistema de Reservas";

            ActualizarEstadoHabitaciones();
        }

        public void ActualizarEstadoHabitaciones()
        {
            listBoxHabitaciones.Items.Clear();
            foreach (var hab in hotelCostaAzul.Habitaciones)
            {
                listBoxHabitaciones.Items.Add(hab.ToString());
            }
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            Form2 formReserva = new Form2(hotelCostaAzul, this, listaClientes);
            formReserva.ShowDialog();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            int reservaId = 1;
            string resultado = hotelCostaAzul.RealizarCheckIn(reservaId);

            MessageBox.Show(resultado, "CHECK-IN.");
            ActualizarEstadoHabitaciones();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            int reservaId = 1;
            string resultado = hotelCostaAzul.RealizarCheckOut(reservaId);

            MessageBox.Show(resultado, "CHECK-OUT.");
            ActualizarEstadoHabitaciones();
        }

        private void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            int reservaIdACancelar = 1; 

            string resultado = hotelCostaAzul.CancelarReserva(reservaIdACancelar);

            MessageBox.Show(resultado, "CANCELACIÓN DE RESERVA");
            ActualizarEstadoHabitaciones(); 
        }
    }
}

