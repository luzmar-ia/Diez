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
    public partial class Form1 : Form
    {
        private Mercancia inventario;

        public Form1()
        {
            InitializeComponent();
            inventario = new Mercancia();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ActualizarListas();
        }

        private void ActualizarListas()
        {
            listHerramientas.DataSource = null;
            listPintura.DataSource = null;
            listElectricos.DataSource = null;

            listHerramientas.DataSource = inventario.Categorias
                .First(c => c.Nombre == "Herramientas").Productos
                .Select(p => $"{p.Nombre} ({p.Cantidad})").ToList();

            listPintura.DataSource = inventario.Categorias
                .First(c => c.Nombre == "Pintura").Productos
                .Select(p => $"{p.Nombre} ({p.Cantidad})").ToList();

            listElectricos.DataSource = inventario.Categorias
                .First(c => c.Nombre == "Eléctricos").Productos
                .Select(p => $"{p.Nombre} ({p.Cantidad})").ToList();

            lblTotal.Text = $"Valor total del inventario: ${inventario.CalcularValorInventario():N2}";
        }

        private void btnVerInventario_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2(inventario);
            f2.Show();
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3(inventario);
            f3.FormClosed += (s, args) => ActualizarListas();
            f3.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
