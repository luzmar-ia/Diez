using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.UNO
{
    public partial class Form2 : Form
    {
        private List<Auto> listaAutos;
        private Form1 formPrincipal;
        private List<Nivel> listaNiveles; 
        private Random random = new Random(); 


        public Form2(List<Auto> lista, Form1 form1, List<Nivel> niveles)
        {
            InitializeComponent();
            listaAutos = lista;
            formPrincipal = form1;
            listaNiveles = niveles; 

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textPlaca.Text) ||
                 string.IsNullOrWhiteSpace(textColor.Text) ||
                 string.IsNullOrWhiteSpace(textModelo.Text))
            {
                MessageBox.Show("CAMPOS VACIOS");
                return;
            }

            List<Nivel> nivelesDisponibles = listaNiveles.Where(n => !n.EstaLleno).ToList();

            if (!nivelesDisponibles.Any())
            {
                MessageBox.Show("⛔ ERROR: NIVELES LLENOS.");
                return;
            }

            int indiceAleatorio = random.Next(nivelesDisponibles.Count);
            Nivel nivelAsignado = nivelesDisponibles[indiceAleatorio];
            nivelAsignado.Espacios_Ocupados++;

            DateTime horaEntradaCompleta = dtpHoraEntrada.Value;
            Auto auto = new Auto(textPlaca.Text, textColor.Text, textModelo.Text, horaEntradaCompleta, nivelAsignado);
            listaAutos.Add(auto);

            formPrincipal.ActualizarDataGrid();
            formPrincipal.ActualizarListBox();

            this.Close();
        }
    }
}
