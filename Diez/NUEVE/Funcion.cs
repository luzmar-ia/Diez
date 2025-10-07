using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.NUEVE
{
    public class Funcion
    {
        public string Pelicula { get; set; }
        public string Horario { get; set; }
        public Sala SalaAsignada { get; set; }
        public List<Boleto> Boletos { get; set; }

        public Funcion(string pelicula, string horario, Sala sala)
        {
            Pelicula = pelicula;
            Horario = horario;
            SalaAsignada = sala;
            Boletos = new List<Boleto>();

            for (int i = 1; i <= sala.Capacidad; i++)
            {
                Boletos.Add(new Boleto($"A{i}", 80m));
            }
        }

        public int AsientosOcupados()
        {
            int count = 0;
            foreach (var b in Boletos)
                if (b.Vendido) count++;
            return count;
        }

        public int AsientosLibres()
        {
            return SalaAsignada.Capacidad - AsientosOcupados();
        }

        public override string ToString()
        {
            return $"{Pelicula} - {Horario} - {SalaAsignada}";
        }
    }
}
