using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.NUEVE
{
    public partial class Form1 : Form
    {
        private Form2 formFunciones;
        private Funcion funcionSeleccionada;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            formFunciones = new Form2();

        }

        private void lblOcupados_Click(object sender, EventArgs e)
        {

        }

        private void btnFunciones_Click(object sender, EventArgs e)
        {
            formFunciones.ShowDialog();
            ActualizarListaFunciones();
        }

        private void ActualizarListaFunciones()
        {
            listFunciones.Items.Clear();
            foreach (var f in formFunciones.Funciones)
            {
                listFunciones.Items.Add(f);
            }
        }

        private void listFunciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            funcionSeleccionada = (Funcion)listFunciones.SelectedItem;
            comboAsientos.Items.Clear();
            if (funcionSeleccionada != null)
            {
                foreach (var b in funcionSeleccionada.Boletos)
                {
                    if (!b.Vendido)
                        comboAsientos.Items.Add(b.Asiento);
                }
            }
            MostrarEstado();
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            if (funcionSeleccionada == null || comboAsientos.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una función y un asiento.");
                return;
            }

            string asientoSel = comboAsientos.SelectedItem.ToString();
            var boleto = funcionSeleccionada.Boletos.First(b => b.Asiento == asientoSel);
            boleto.Vendido = true;

            MessageBox.Show($"Boleto comprado para {funcionSeleccionada.Pelicula} - Asiento {asientoSel}");
            listFunciones_SelectedIndexChanged(null, null);
        }

        private void MostrarEstado()
        {
            if (funcionSeleccionada != null)
            {
                lblOcupados.Text = $"Ocupados: {funcionSeleccionada.AsientosOcupados()}";
                lblLibres.Text = $"Libres: {funcionSeleccionada.AsientosLibres()}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
