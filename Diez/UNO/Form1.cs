using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Diez.UNO;

namespace Diez
{
    public partial class Form1 : Form
    {
        private List<Auto> listaAutos = new List<Auto>();
        private List<Nivel> listaNiveles = new List<Nivel>();
        private const decimal TARIFA_POR_HORA = 40.00m; // Define el costo por hora

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listaNiveles.Add(new Nivel("Nivel 1", 4));
            listaNiveles.Add(new Nivel("Nivel 2", 4));
            listaNiveles.Add(new Nivel("Nivel 3", 4));
            listaNiveles.Add(new Nivel("Nivel 4", 4));

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Add("Placa", "PLACA");
            dataGridView1.Columns.Add("Color", "COLOR");
            dataGridView1.Columns.Add("Modelo", "MODELO");
            dataGridView1.Columns.Add("Hora_de_Entrada", "HORA DE ENTRADA");
            dataGridView1.Columns.Add("Nivel", "NIVEL");
            dataGridView1.Columns.Add("Hora_de_Salida", "HORA DE SALIDA");
            dataGridView1.Columns.Add("Tarifa_Final", "COMISIÓN");
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ActualizarListBox();
        }

        private void btnAuto_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(listaAutos, this, listaNiveles);
            form2.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void ActualizarDataGrid()
        {
            dataGridView1.Rows.Clear();
            foreach (var auto in listaAutos)
            {
                string horaFormateadaEntrada = auto.Hora_de_Entrada.ToString("HH:mm");
                string horaFormateadaSalida = auto.Hora_de_Salida.HasValue ? auto.Hora_de_Salida.Value.ToString("HH:mm") : "";
                string tarifaMostrada = auto.Tarifa > 0 ? auto.Tarifa.ToString("C2") : ""; // C2 es el formato de moneda
                dataGridView1.Rows.Add(auto.Placa, auto.Color, auto.Modelo, horaFormateadaEntrada, auto.Nivel_Asignado.Nombre, horaFormateadaSalida, tarifaMostrada);
            }

            dataGridView1.Refresh();
            Application.DoEvents();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void ActualizarListBox()
        {
            listBox1.Items.Clear();
            foreach (var nivel in listaNiveles)
            {
                listBox1.Items.Add(nivel.ToString());
            }
        }

        private void btnAsalida_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("POR FAVOR SELECCIONAR AUTO QUE SALDRA.");
                return;
            }

            string placaSeleccionada = dataGridView1.SelectedRows[0].Cells["Placa"].Value.ToString();

            Auto autoASalir = listaAutos.FirstOrDefault(a => a.Placa == placaSeleccionada && a.HaSalido == false);

            if (autoASalir == null)
            {
                MessageBox.Show("ERRO: SELECCIONAR AUTO O YA SE REGISTRO SU SALIDA.");
                return;
            }

            DateTime horaSalida = DateTime.Now;
            TimeSpan duracion = horaSalida - autoASalir.Hora_de_Entrada;
            duracion = duracion.Duration();

            int horasCalculadas = (int)Math.Ceiling(duracion.TotalHours);
            int horasTotales = Math.Max(1, horasCalculadas); // Garantiza que siempre sea 1 o más

            autoASalir.Hora_de_Salida = horaSalida;
            autoASalir.Tarifa = horasTotales * TARIFA_POR_HORA;
            autoASalir.HaSalido = true;

            autoASalir.Nivel_Asignado.Espacios_Ocupados--;
            ActualizarListBox();

            MessageBox.Show($"AUTO: {autoASalir.Placa} ha salido.\nDURACIÓN: {horasTotales} horas.\nCOMISIÓN: {autoASalir.Tarifa:C2}", "SALIDA REGISTRADA");
            ActualizarDataGrid();
        }
    }
}

