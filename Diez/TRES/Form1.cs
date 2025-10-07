using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.TRES
{
    public partial class Form1 : Form
    {
        private Orden gestorTareas = new Orden();

        public Form1()
        {
            InitializeComponent();
            CargarPrioridades();

            dataGridViewTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTareas.AllowUserToAddRows = false;

            dataGridViewTareas.CellDoubleClick += dataGridViewTareas_CellDoubleClick;
        }

        private void cmbPrioridad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dtpVencimiento.MinDate = DateTime.Today;

            ActualizarDataGridView(gestorTareas.ObtenerTodasLasTareas());
        }

        private void CargarPrioridades()
        {
            cmbPrioridad.DataSource = Enum.GetValues(typeof(Prioridad));
            cmbPrioridad.SelectedIndex = 1; 
        }

        private bool columnasConfiguradas = false;

        private void ActualizarDataGridView(List<Tarea> tareasAMostrar)
        {
            dataGridViewTareas.DataSource = null;
            dataGridViewTareas.DataSource = tareasAMostrar;

            if (dataGridViewTareas.Columns.Contains("ID"))
            {
                dataGridViewTareas.Columns["ID"].HeaderText = "ID";
                dataGridViewTareas.Columns["ID"].Width = 50;
            }
            if (dataGridViewTareas.Columns.Contains("TITULO"))
            {
                dataGridViewTareas.Columns["TITULO"].HeaderText = "TITULO";
                dataGridViewTareas.Columns["TITULO"].Width = 150;
            }
            if (dataGridViewTareas.Columns.Contains("DESCRIPCIÓN"))
            {
                dataGridViewTareas.Columns["DESCRIPCIÓN"].HeaderText = "DESCRIPCIÓN";
                dataGridViewTareas.Columns["DESCRIPCIÓN"].Width = 150;
            }
            if (dataGridViewTareas.Columns.Contains("PRIORIDAD"))
            {
                dataGridViewTareas.Columns["PRIORIDAD"].HeaderText = "PRIORIDAD";
                dataGridViewTareas.Columns["PRIORIDAD"].Width = 80;
            }
            if (dataGridViewTareas.Columns.Contains("VENCIMIENTO"))
            {
                dataGridViewTareas.Columns["VENCIMIENTO"].HeaderText = "VENCIMIENTO";
                dataGridViewTareas.Columns["VENCIMIENTO"].DefaultCellStyle.Format = "d"; 
                dataGridViewTareas.Columns["VENCIMIENTO"].Width = 100;
            }
            if (dataGridViewTareas.Columns.Contains("RESPONSABLE"))
            {
                dataGridViewTareas.Columns["RESPONSABLE"].HeaderText = "RESPONSABLE";
                dataGridViewTareas.Columns["RESPONSABLE"].Width = 120;
            }
            if (dataGridViewTareas.Columns.Contains("EstaCompletada"))
            {
                dataGridViewTareas.Columns["EstaCompletada"].Visible = false;
            }
            if (dataGridViewTareas.Columns.Contains("ESTADO"))
            {
                dataGridViewTareas.Columns["ESTADO"].HeaderText = "ESTADO";
                dataGridViewTareas.Columns["ESTADO"].Width = 100;
                dataGridViewTareas.Columns["ESTADO"].ReadOnly = true;

                dataGridViewTareas.Columns["EstadoTexto"].DisplayIndex = dataGridViewTareas.Columns.Count - 1;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewTareas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textTitulo.Text) || string.IsNullOrWhiteSpace(textResponsable.Text))
            {
                MessageBox.Show("Título y Responsable son campos obligatorios.", "Error de Datos");
                return;
            }

            // Obtener los datos del formulario
            string titulo = textTitulo.Text;
            string descripcion = textDescripcion.Text;
            Prioridad prioridad = (Prioridad)cmbPrioridad.SelectedItem;
            DateTime vencimiento = dtpVencimiento.Value.Date;
            string responsable = textResponsable.Text;

            gestorTareas.AgregarTarea(titulo, descripcion, prioridad, vencimiento, responsable);

            textTitulo.Clear();
            textDescripcion.Clear();
            textResponsable.Clear();
            ActualizarDataGridView(gestorTareas.ObtenerTodasLasTareas());
        }

        private void dataGridViewTareas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Tarea tareaSeleccionada = dataGridViewTareas.Rows[e.RowIndex].DataBoundItem as Tarea;

            if (tareaSeleccionada != null && !tareaSeleccionada.EstaCompletada)
            {
                tareaSeleccionada.MarcarComoCompletada();
                MessageBox.Show($"Tarea '{tareaSeleccionada.Titulo}' marcada como completada.", "Tarea Completada");
            }

            ActualizarDataGridView(gestorTareas.ObtenerTodasLasTareas());
        }        

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string responsable = textFiltroR.Text.Trim();

            if (string.IsNullOrWhiteSpace(responsable))
            {
                ActualizarDataGridView(gestorTareas.ObtenerTodasLasTareas());
            }
            else
            {
                var tareasFiltradas = gestorTareas.FiltrarPorResponsable(responsable);
                ActualizarDataGridView(tareasFiltradas);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var reporte = gestorTareas.GenerarReportePendientesPorPrioridad();

            MessageBox.Show($"Reporte generado: {reporte.Count} Tareas Pendientes, ordenadas por Prioridad.", "Reporte");

            ActualizarDataGridView(reporte);
        }

        private void textFiltroR_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
 