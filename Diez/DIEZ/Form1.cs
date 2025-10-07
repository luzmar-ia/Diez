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
    public partial class Form1 : Form
    {
        public List<Curso> Cursos;
        public List<Estudiante> Estudiantes;

        public Form1()
        {
            InitializeComponent();
            Cursos = new List<Curso>();
            Estudiantes = new List<Estudiante>();

            ConfigurarDataGridView();
        }

        private void ConfigurarDataGridView()
        {
            dataGridViewCursos.Columns.Clear();
            dataGridViewCursos.Columns.Add("Titulo", "Curso");
            dataGridViewCursos.Columns.Add("Instructor", "Instructor");
            dataGridViewCursos.Columns.Add("Lecciones", "# Lecciones");
            dataGridViewCursos.Columns.Add("Precio", "Precio");
        }

        public void ActualizarCursos()
        {
            dataGridViewCursos.Rows.Clear();
            foreach (var c in Cursos)
            {
                dataGridViewCursos.Rows.Add(c.Titulo, c.Instructor, c.Lecciones.Count, c.Precio.ToString("0.00"));
            }
        }

        public void ActualizarEstudiantes()
        {
            listBoxEstudiantes.Items.Clear();
            foreach (var e in Estudiantes)
            {
                foreach (var c in e.CursosInscritos)
                    listBoxEstudiantes.Items.Add($"{e.Nombre} - {c.Titulo}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2(this);
            f2.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3(this);
            f3.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
