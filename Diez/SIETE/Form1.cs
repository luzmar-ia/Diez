using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.SIETE
{
    public partial class Form1 : Form
    {
        private List<Materia> materias;

        public Form1()
        {
            InitializeComponent();
            materias = new List<Materia>();
        }

        private void comboMaterias_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrarAlumno_Click(object sender, EventArgs e)
        {
            string materiaSeleccionada = comboMaterias.SelectedItem.ToString();
            Materia materia = materias.FirstOrDefault(m => m.Nombre == materiaSeleccionada);

            Form2 f2 = new Form2(materia);
            f2.ShowDialog();

            ActualizarTabla(materia);
        }

        private void ActualizarTabla(Materia materia)
        {
            dataGridView1.Rows.Clear();

            foreach (var alumno in materia.Alumnos)
            {
                double promedio = alumno.CalcularPromedio(materia.Nombre);
                string estado = alumno.EstaAprobado(materia.Nombre) ? "Aprobado" : "Reprobado";

                dataGridView1.Rows.Add(alumno.Nombre, promedio.ToString("0.00"), estado);
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            string materiaSeleccionada = comboMaterias.SelectedItem.ToString();
            Materia materia = materias.FirstOrDefault(m => m.Nombre == materiaSeleccionada);

            var mejores = materia.ObtenerMejoresPromedios();

            textReporte.Clear();
            textReporte.AppendText($"🏆 Mejores Promedios en {materia.Nombre}\r\n\r\n");

            foreach (var a in mejores)
            {
                textReporte.AppendText($"{a.Nombre}: {a.CalcularPromedio(materia.Nombre):0.00}\r\n");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            materias.Add(new Materia("Matemáticas"));
            materias.Add(new Materia("Español"));
            materias.Add(new Materia("Física"));
            comboMaterias.DataSource = materias.Select(m => m.Nombre).ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
