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
    public partial class Form2 : Form
    {
        private List<Libro> libros;

        public Form2(List<Libro> lista)
        {
            InitializeComponent();
            libros = lista;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string titulo = textTitulo.Text.Trim();
            string autor = textAutor.Text.Trim();
            string isbn = textISBN.Text.Trim();
            string categoria = textCategoria.Text.Trim();
            if (!int.TryParse(textCopias.Text.Trim(), out int copias))
            {
                MessageBox.Show("Ingrese un número válido de copias.");
                return;
            }

            if (string.IsNullOrEmpty(titulo) || string.IsNullOrEmpty(autor) || string.IsNullOrEmpty(isbn) || string.IsNullOrEmpty(categoria))
            {
                MessageBox.Show("Debe llenar todos los campos.");
                return;
            }

            libros.Add(new Libro(titulo, autor, isbn, categoria, copias));
            MessageBox.Show("Libro agregado correctamente.");
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            textTitulo.Clear();
            textAutor.Clear();
            textISBN.Clear();
            textCategoria.Clear();
            textCopias.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
