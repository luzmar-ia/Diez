using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diez.SEIS
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public string Categoria { get; set; }
        public int Copias { get; set; }

        public Libro(string titulo, string autor, string isbn, string categoria, int copias)
        {
            Titulo = titulo;
            Autor = autor;
            ISBN = isbn;
            Categoria = categoria;
            Copias = copias;
        }
    }
}
