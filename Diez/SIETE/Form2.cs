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
    public partial class Form2 : Form
    {
        private Materia materia;

        public Form2(Materia materia)
        {
            InitializeComponent();
            this.materia = materia;
            textMateria.Text = materia.Nombre;
            ConfigurarTabla();
            ActualizarTabla();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = textNombre.Text.Trim();
            string materiaTxt = textMateria.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(materiaTxt))
            {
                MessageBox.Show("Por favor llena todos los campos.");
                return;
            }

            if (!double.TryParse(textP1.Text, out double p1) ||
                !double.TryParse(textP2.Text, out double p2) ||
                !double.TryParse(textP3.Text, out double p3) ||
                !double.TryParse(textFinal.Text, out double final))
            {
                MessageBox.Show("Las calificaciones deben ser numéricas.");
                return;
            }

            // Crear alumno y guardar calificaciones
            Alumno alumno = new Alumno(nombre);
            alumno.Calificaciones[materiaTxt] = (p1, p2, p3, final);
            materia.Alumnos.Add(alumno);

            double promedio = alumno.CalcularPromedio(materiaTxt);
            string estado = alumno.EstaAprobado(materiaTxt) ? "Aprobado" : "Reprobado";

            // Asegurar que existan columnas antes de agregar filas
            if (dataGridView1.Columns.Count == 0)
                ConfigurarTabla();

            // Agregar a la tabla del mismo formulario
            dataGridView1.Rows.Add(nombre, materiaTxt, p1, p2, p3, final, promedio.ToString("0.00"), estado);

            MessageBox.Show("✅ Alumno registrado con éxito.");

            Limpiar();
        }
        private void Limpiar()
        {
            textNombre.Clear();
            textP1.Clear();
            textP2.Clear();
            textP3.Clear();
            textFinal.Clear();
        }

        private void ConfigurarTabla()
        {
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("colNombre", "Alumno");
                dataGridView1.Columns.Add("colMateria", "Materia");
                dataGridView1.Columns.Add("colP1", "P1");
                dataGridView1.Columns.Add("colP2", "P2");
                dataGridView1.Columns.Add("colP3", "P3");
                dataGridView1.Columns.Add("colFinal", "Final");
                dataGridView1.Columns.Add("colPromedio", "Promedio");
                dataGridView1.Columns.Add("colEstado", "Estado");
            }

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ActualizarTabla()
        {
            if (dataGridView1.Columns.Count == 0)
                ConfigurarTabla();

            dataGridView1.Rows.Clear();

            foreach (var a in materia.Alumnos)
            {
                if (a.Calificaciones.ContainsKey(materia.Nombre))
                {
                    var c = a.Calificaciones[materia.Nombre];
                    double promedio = a.CalcularPromedio(materia.Nombre);
                    string estado = a.EstaAprobado(materia.Nombre) ? "Aprobado" : "Reprobado";

                    dataGridView1.Rows.Add(a.Nombre, materia.Nombre, c.P1, c.P2, c.P3, c.Final, promedio.ToString("0.00"), estado);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
