using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.CUATRO
{
    public partial class Form1 : Form
    {
        private List<Mascota> mascotas = new List<Mascota>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ActualizarDataGrid();
        }

        private void ActualizarDataGrid()
        {
            dataGridView1.Rows.Clear();
            foreach (var mascota in mascotas)
            {
                foreach (var consulta in mascota.HistorialClinico)
                {
                    dataGridView1.Rows.Add(mascota.Nombre, consulta.Fecha.ToShortDateString(), consulta.Diagnostico, consulta.Tratamiento, consulta.Pagada ? "Pagada" : "Pendiente");
                }
            }
        }

        private void btnNuevaConsulta_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2(mascotas);
            f2.ShowDialog();
            ActualizarDataGrid();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3(mascotas);
            f3.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
