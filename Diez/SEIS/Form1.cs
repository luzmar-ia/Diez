using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.SEIS
{
    public partial class Form1 : Form
    {
        private List<Libro> libros = new List<Libro>();
        private List<Prestamo> prestamos = new List<Prestamo>();
        private List<Alumno> alumnos = new List<Alumno>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Alumno", "Alumno");
            dataGridView1.Columns.Add("Matricula", "Matrícula");
            dataGridView1.Columns.Add("Libro", "Libro");
            dataGridView1.Columns.Add("Inicio", "Fecha Inicio");
            dataGridView1.Columns.Add("Devolucion", "Fecha Devolución");
            dataGridView1.Columns.Add("Estado", "Estado");
            dataGridView1.Columns.Add("Multa", "Multa");
        }

        private void btnAgregarLibro_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2(libros);
            f2.ShowDialog();
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            string nombre = textAlumno.Text;
            string matricula = textMatricula.Text;
            string isbn = textISBN.Text;
            DateTime inicio = dateTimePicker1.Value;
            DateTime devolucion = dateTimePicker2.Value;

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(matricula) || string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("Debe llenar todos los campos.");
                return;
            }

            Alumno alumno = alumnos.FirstOrDefault(a => a.Matricula == matricula);
            if (alumno == null)
            {
                alumno = new Alumno(nombre, matricula);
                alumnos.Add(alumno);
            }

            Libro libro = libros.FirstOrDefault(l => l.ISBN == isbn);
            if (libro == null)
            {
                MessageBox.Show("Libro no encontrado.");
                return;
            }

            if (!alumno.PuedePrestar())
            {
                MessageBox.Show("El alumno ya tiene 3 préstamos activos.");
                return;
            }

            if (libro.Copias <= 0)
            {
                MessageBox.Show("No hay copias disponibles.");
                return;
            }

            Prestamo nuevo = new Prestamo(alumno, libro, inicio, devolucion);
            prestamos.Add(nuevo);
            alumno.Prestamos.Add(nuevo);
            libro.Copias--;

            ActualizarTabla();
        }

        private void ActualizarTabla()
        {
            dataGridView1.Rows.Clear();
            foreach (var p in prestamos)
            {
                dataGridView1.Rows.Add(
                    p.Alumno.Nombre,
                    p.Alumno.Matricula,
                    p.Libro.Titulo,
                    p.FechaInicio.ToShortDateString(),
                    p.FechaDevolucion.ToShortDateString(),
                    p.Estado,
                    p.CalcularMulta()
                );
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            var topLibros = prestamos
               .Where(p => p.FechaInicio.Month == DateTime.Now.Month)
               .GroupBy(p => p.Libro.Titulo)
               .Select(g => new { Libro = g.Key, Cantidad = g.Count() })
               .OrderByDescending(g => g.Cantidad)
               .Take(5);

            string mensaje = "📚 Libros más prestados del mes:\n\n";
            foreach (var l in topLibros)
                mensaje += $"{l.Libro}: {l.Cantidad} préstamos\n";

            MessageBox.Show(mensaje);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
