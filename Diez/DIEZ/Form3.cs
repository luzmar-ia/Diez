using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.DIEZ
{
    public partial class Form3 : Form
    {
        private Form1 principal;

        public Form3(Form1 form1)
        {
            InitializeComponent();
            principal = form1;

            dataGridViewLecciones.Columns.Add("Titulo", "Título");
            dataGridViewLecciones.Columns.Add("Duracion", "Duración");
            dataGridViewLecciones.Columns.Add("Material", "Material");
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string titulo = textLeccion.Text.Trim();
            if (!double.TryParse(textDuracion.Text, out double duracion))
            {
                MessageBox.Show("Duración inválida");
                return;
            }
            string material = textMaterial.Text.Trim();

            dataGridViewLecciones.Rows.Add(titulo, duracion, material);

            textLeccion.Clear();
            textDuracion.Clear();
            textMaterial.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string titulo = textTitulo.Text.Trim();
            string instructor = textInstructor.Text.Trim();
            if (!double.TryParse(textPrecio.Text, out double precio))
            {
                MessageBox.Show("Precio inválido");
                return;
            }

            Curso curso = new Curso(titulo, instructor, precio);
            foreach (DataGridViewRow row in dataGridViewLecciones.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    string t = row.Cells[0].Value.ToString();
                    double d = double.Parse(row.Cells[1].Value.ToString());
                    string m = row.Cells[2].Value.ToString();
                    curso.AgregarLeccion(new Leccion(t, d, m));
                }
            }

            principal.Cursos.Add(curso);
            principal.ActualizarCursos();
            MessageBox.Show("Curso registrado correctamente");

            textTitulo.Clear();
            textInstructor.Clear();
            textPrecio.Clear();
            dataGridViewLecciones.Rows.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
