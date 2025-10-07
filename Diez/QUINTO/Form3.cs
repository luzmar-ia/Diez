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
    public partial class Form3 : Form
    {
        private Mercancia inventario;

        public Form3(Mercancia m)
        {
            InitializeComponent();
            inventario = m;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            comboCategoria.DataSource = inventario.Categorias.Select(c => c.Nombre).ToList();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string categoria = comboCategoria.SelectedItem.ToString();
            string codigo = textCodigo.Text;
            string nombre = textNombre.Text;
            int cantidad = int.Parse(textCantidad.Text);
            decimal precio = decimal.Parse(textPrecio.Text);
            int minimo = int.Parse(textMinimo.Text);

            Producto nuevo = new Producto(codigo, nombre, cantidad, precio, minimo);
            inventario.RegistrarEntrada(categoria, nuevo);

            MessageBox.Show("Producto agregado correctamente.", "Éxito");
            this.Close();
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            string codigo = textCodigo.Text;
            int cantidad = int.Parse(textCantidad.Text);

            bool vendido = inventario.RegistrarVenta(codigo, cantidad);

            if (vendido)
                MessageBox.Show("Venta registrada correctamente");
            else
                MessageBox.Show("No hay suficiente stock o el código no existe");

            this.Close();
        }
    }
}
