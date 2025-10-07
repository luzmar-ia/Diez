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
    public partial class Form2 : Form
    {
        private Hotel hotel;
        private Cliente cliente;
        private Form1 formPrincipal;

        public Form2(Hotel hotelInstance, Form1 principal, List<Cliente> clientes)
        {
            InitializeComponent();
            this.hotel = hotelInstance;
            this.formPrincipal = principal;
            this.listaClientes = clientes;

            dtpInicio.MinDate = DateTime.Today;
            dtpFin.MinDate = DateTime.Today.AddDays(1);

            CargarHabitacionesDisponibles();
        }

        private List<Cliente> listaClientes;

        private void CargarHabitacionesDisponibles()
        {
            listBoxHabitacionesDisp.Items.Clear();
            var disponibles = hotel.Habitaciones.Where(h => h.Estado == EstadoHabitacion.Disponible);

            foreach (var hab in disponibles)
            {
                listBoxHabitacionesDisp.Items.Add(hab);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnConfirmarReserva_Click(object sender, EventArgs e)
        {
            string nombre = textCliente.Text.Trim();
            string email = textEmail.Text.Trim();
            string telefono = textTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("Debe ingresar el nombre, email y teléfono del cliente.", "Datos Incompletos");
                return;
            }

            DateTime inicio = dtpInicio.Value.Date;
            DateTime fin = dtpFin.Value.Date;

            if (inicio >= fin)
            {
                MessageBox.Show("ERROR DE FECHA.");
                return;
            }

            List<int> habitacionesSeleccionadas = new List<int>();

            foreach (var item in listBoxHabitacionesDisp.SelectedItems)
            {
                if (item is Diez.DOS.Habitacion hab)
                {
                    habitacionesSeleccionadas.Add(hab.Numero);
                }
            }

            if (!habitacionesSeleccionadas.Any())
            {
                MessageBox.Show("ERROR DE SELECCIÓN.");
                return;
            }

            // 2. CREAR NUEVO CLIENTE
            // Necesitamos obtener el próximo ID. Usaremos una propiedad/función en Form1.
            int nuevoClienteId = formPrincipal.ObtenerSiguienteClienteId();
            Cliente nuevoCliente = new Cliente(nuevoClienteId, nombre, email, telefono);

            // 3. REGISTRAR EL CLIENTE en la lista principal
            listaClientes.Add(nuevoCliente);

            string resultado = hotel.Reservar(nuevoCliente, habitacionesSeleccionadas, inicio, fin);

            MessageBox.Show(resultado, "RESERVA");

            formPrincipal.ActualizarEstadoHabitaciones();

            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textCliente_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
