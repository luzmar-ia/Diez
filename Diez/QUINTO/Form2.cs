using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.QUINTO
{
    public partial class Form2 : Form
    {
        private Mercancia inventario;

        public Form2(Mercancia m)
        {
            InitializeComponent();
            inventario = m;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            ActualizarTabla();
        }

        private void ActualizarTabla()
        {
            var lista = inventario.ObtenerProductos()
                .Select(p => new
                {
                    p.Codigo,
                    p.Nombre,
                    p.Cantidad,
                    p.PrecioUnitario,
                    p.Minimo,
                    p.ValorTotal,
                    Alerta = p.EnStockMinimo() ? "⚠️ BAJO STOCK." : ""
                }).ToList();

            dataGridView1.DataSource = lista;

            decimal total = inventario.CalcularValorInventario();
            lblTotal.Text = $"Valor total del inventario: ${total:N2}";
        }
    }
}
