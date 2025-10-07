using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diez.CUATRO
{
    public partial class Form3 : Form
    {
        private List<Mascota> mascotas;

        public Form3(List<Mascota> lista)
        {
            InitializeComponent();
            mascotas = lista;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            comboMascotas.DataSource = null;
            comboMascotas.DataSource = mascotas;
            comboMascotas.DisplayMember = "Nombre";
        }

        private void comboMascotas_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            Mascota seleccionada = comboMascotas.SelectedItem as Mascota;
            if (seleccionada != null)
            {
                foreach (var consulta in seleccionada.HistorialClinico)
                {
                    if (consulta.Recetas.Count > 0)
                    {
                        foreach (var receta in consulta.Recetas)
                        {
                            dataGridView1.Rows.Add(
                                consulta.Fecha.ToShortDateString(),
                                consulta.Diagnostico,
                                consulta.Tratamiento,
                                receta.Medicamento,
                                receta.Dosis,
                                receta.Duracion,
                                consulta.Pagada ? "Pagada" : "Pendiente"
                            );
                        }
                    }
                    else
                    {
                        dataGridView1.Rows.Add(
                            consulta.Fecha.ToShortDateString(),
                            consulta.Diagnostico,
                            consulta.Tratamiento,
                            "",
                            "",
                            "",
                            consulta.Pagada ? "Pagada" : "Pendiente"
                        );
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
