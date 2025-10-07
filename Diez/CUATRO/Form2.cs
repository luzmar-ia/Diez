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
    public partial class Form2 : Form
    {
        private List<Mascota> listaMascotas;

        public Form2(List<Mascota> mascotas)
        {
            InitializeComponent();
            listaMascotas = mascotas;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Mascota mascota = new Mascota()
                {
                    Nombre = textNombreMascota.Text,
                    Especie = textEspecie.Text,
                    Raza = textRaza.Text,
                    Edad = int.Parse(textEdad.Text),
                    NombreDueño = textDueño.Text,
                    TelefonoDueño = textTelefono.Text
                };

                Consulta consulta = new Consulta()
                {
                    Fecha = dateTimePicker1.Value,
                    Diagnostico = textDiagnostico.Text,
                    Tratamiento = textTratamiento.Text,
                    Pagada = checkPagada.Checked
                };

                Receta receta = new Receta()
                {
                    Medicamento = textMedicamento.Text,
                    Dosis = textDosis.Text,
                    Duracion = textDuracion.Text
                };

                consulta.Recetas.Add(receta);
                mascota.HistorialClinico.Add(consulta);
                listaMascotas.Add(mascota);

                MessageBox.Show("Consulta registrada correctamente.", "Registro exitoso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}
