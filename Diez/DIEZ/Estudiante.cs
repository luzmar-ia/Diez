using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.DIEZ
{
    public class Estudiante
    {
        public string Nombre { get; set; }
        public List<Curso> CursosInscritos { get; set; }
        public Dictionary<Curso, List<Leccion>> LeccionesCompletadas { get; set; }

        public Estudiante(string nombre)
        {
            Nombre = nombre;
            CursosInscritos = new List<Curso>();
            LeccionesCompletadas = new Dictionary<Curso, List<Leccion>>();
        }

        public void InscribirseCurso(Curso curso)
        {
            if (!CursosInscritos.Contains(curso))
            {
                CursosInscritos.Add(curso);
                LeccionesCompletadas[curso] = new List<Leccion>();
            }
        }

        public void MarcarLeccionCompletada(Curso curso, Leccion leccion)
        {
            if (CursosInscritos.Contains(curso) && !LeccionesCompletadas[curso].Contains(leccion))
                LeccionesCompletadas[curso].Add(leccion);
        }

        public double CalcularProgreso(Curso curso)
        {
            if (!LeccionesCompletadas.ContainsKey(curso) || curso.Lecciones.Count == 0)
                return 0;

            return (LeccionesCompletadas[curso].Count / (double)curso.Lecciones.Count) * 100;
        }

        public bool GenerarCertificado(Curso curso)
        {
            return CalcularProgreso(curso) >= 100;
        }
    }
}
