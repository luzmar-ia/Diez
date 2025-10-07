using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.UNO
{
    public class Auto
    {
        public string Placa { get; set; }
        public string Color { get; set; }
        public string Modelo { get; set; }
        public DateTime Hora_de_Entrada { get; set; }
        public Nivel Nivel_Asignado { get; set; }
        public DateTime? Hora_de_Salida { get; set; } // Nullable para cuando no ha salido
        public decimal Tarifa { get; set; }
        public bool HaSalido { get; set; } = false; // Bandera para evitar múltiples salidas

        public Auto(string placa, string color, string modelo, DateTime hora_de_entrada, Nivel nivel_asignado)
        {
            Placa = placa;
            Color = color;
            Modelo = modelo;
            Hora_de_Entrada = hora_de_entrada;
            Nivel_Asignado = nivel_asignado;
        }
    }
}
