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
    public partial class Form2 : Form
    {
        private Form1 principal;

        public Form2(Form1 form1)
        {
            InitializeComponent();
            principal = form1;

            comboBox1.DataSource = principal.Cursos.Select(c => c.Titulo).ToList();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = textNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingrese nombre del estudiante");
                return;
            }

            string cursoSeleccionado = comboBox1.SelectedItem.ToString();
            Curso curso = principal.Cursos.First(c => c.Titulo == cursoSeleccionado);

            Estudiante nuevoEstudiante = new Estudiante(nombre);
            nuevoEstudiante.InscribirseCurso(curso);
            principal.Estudiantes.Add(nuevoEstudiante);

            principal.ActualizarEstudiantes();
            MessageBox.Show("Estudiante registrado correctamente");
            textNombre.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
