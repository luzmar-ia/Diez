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
    public partial class Form2 : Form
    {
        private List<Platillo> platillos;

        public Form2(List<Platillo> listaPlatillos)
        {
            InitializeComponent();
            platillos = listaPlatillos;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardarPlatillo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textNombre.Text) || string.IsNullOrWhiteSpace(textPrecio.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            Platillo p = new Platillo
            {
                Nombre = textNombre.Text,
                Precio = decimal.Parse(textPrecio.Text),
                TiempoPreparacion = int.Parse(textTiempo.Text)
            };

            platillos.Add(p);
            listPlatillos.Items.Add(p);
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            textNombre.Clear();
            textPrecio.Clear();
            textTiempo.Clear();
        }
    }
}
