using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.TRES
{
    public class Orden
    {
        private List<Tarea> listaTareas { get; set; } = new List<Tarea>();
        private int contadorId = 1;

        public void AgregarTarea(string titulo, string descripcion, Prioridad prioridad, DateTime vencimiento, string responsable)
        {
            Tarea nuevaTarea = new Tarea(
                contadorId++,
                titulo,
                descripcion,
                prioridad,
                vencimiento,
                responsable
            );
            listaTareas.Add(nuevaTarea);
        }

        public Tarea ObtenerTareaPorId(int id)
        {
            return listaTareas.FirstOrDefault(t => t.Id == id);
        }

        public List<Tarea> FiltrarPorResponsable(string responsable)
        {
            return listaTareas
                .Where(t => t.Responsable.Equals(responsable, StringComparison.OrdinalIgnoreCase) && !t.EstaCompletada)
                .ToList();
        }

        public List<Tarea> GenerarReportePendientesPorPrioridad()
        {
            return listaTareas
                .Where(t => !t.EstaCompletada)
                .OrderByDescending(t => t.NivelPrioridad) // Alta, Media, Baja
                .ThenBy(t => t.FechaVencimiento)
                .ToList();
        }

        public List<Tarea> ObtenerTodasLasTareas()
        {
            return listaTareas;
        }
    }
}
