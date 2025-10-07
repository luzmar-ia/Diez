using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.OCHO
{
    public partial class Form1 : Form
    {
        private List<Platillo> platillosDisponibles = new List<Platillo>();
        private List<Pedido> pedidos = new List<Pedido>();
        private Pedido pedidoActual;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboEstado.Items.Add("Abierto");
            comboEstado.Items.Add("Cerrado");
            comboEstado.SelectedIndex = 0;
        }

        private void btnNuevoPedido_Click(object sender, EventArgs e)
        {
            pedidoActual = new Pedido
            {
                Numero = int.Parse(textNumero.Text),
                Mesero = textMesero.Text,
                Cerrado = comboEstado.SelectedItem.ToString() == "Cerrado"
            };
            listPlatillos.Items.Clear();
        }

        private void btnAgregarPlatillo_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(platillosDisponibles);
            form2.ShowDialog();

            listPlatillos.Items.Clear();
            foreach (var p in platillosDisponibles)
                listPlatillos.Items.Add(p);
        }

        private void btnAgregarPedido_Click(object sender, EventArgs e)
        {
            if (pedidoActual == null)
            {
                MessageBox.Show("Primero crea un pedido nuevo.");
                return;
            }

            pedidoActual.Platillos.AddRange(platillosDisponibles);
            pedidos.Add(pedidoActual);

            listPedidos.Items.Clear();
            foreach (var p in pedidos)
                listPedidos.Items.Add(p);

            MessageBox.Show($"Pedido #{pedidoActual.Numero} agregado correctamente.");
            platillosDisponibles.Clear();
        }

        private void btnCerrarPedido_Click(object sender, EventArgs e)
        {
            if (pedidoActual == null)
            {
                MessageBox.Show("No hay pedido abierto.");
                return;
            }

            pedidoActual.Cerrado = true;
            decimal subtotal = pedidoActual.CalcularSubtotal();
            decimal iva = pedidoActual.CalcularIVA();
            decimal total = pedidoActual.CalcularTotal();

            MessageBox.Show($"Cuenta del Pedido #{pedidoActual.Numero}\n" +
                            $"Subtotal: ${subtotal}\n" +
                            $"IVA: ${iva}\n" +
                            $"Total: ${total}");
        }

        private void btnGuardarPlatillo_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
