using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.TRES
{
    public enum Prioridad { Baja, Media, Alta }

    public class Tarea
    {
        public int Id { get; private set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public Prioridad NivelPrioridad { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Responsable { get; set; }
        public bool EstaCompletada { get; private set; } = false; 

        public Tarea(int id, string titulo, string descripcion, Prioridad prioridad, DateTime vencimiento, string responsable)
        {
            Id = id;
            Titulo = titulo;
            Descripcion = descripcion;
            NivelPrioridad = prioridad;
            FechaVencimiento = vencimiento;
            Responsable = responsable;
        }

        public void MarcarComoCompletada()
        {
            EstaCompletada = true;
        }

        public void Reasignar(string nuevoResponsable)
        {
            Responsable = nuevoResponsable;
        }

        public string EstadoTexto
        {
            get
            {
                return EstaCompletada ? "Completada" : "Pendiente";
            }
        }
    }
}
