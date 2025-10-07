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
    public partial class Form2 : Form
    {
        public List<Funcion> Funciones { get; set; } = new List<Funcion>();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 3;
            dataGridView1.Columns[0].Name = "Película";
            dataGridView1.Columns[1].Name = "Horario";
            dataGridView1.Columns[2].Name = "Sala";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string pelicula = textPelicula.Text;
                string horario = textHorario.Text;
                int numeroSala = int.Parse(textSala.Text);
                int capacidad = int.Parse(textCapacidad.Text);

                Sala sala = new Sala(numeroSala, capacidad);
                Funcion funcion = new Funcion(pelicula, horario, sala);
                Funciones.Add(funcion);

                dataGridView1.Rows.Add(pelicula, horario, $"Sala {numeroSala}");
                textPelicula.Clear();
                textHorario.Clear();
                textSala.Clear();
                textCapacidad.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar función: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
