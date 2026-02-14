using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosProgramacion
{
    public class Libro
    {
       public String titulo { get; set; }
       public String autor { get; set; }
       public int paginas { get; set; }

        public void MostrarInformacion()
        {
            Console.WriteLine("----------Bienvenidos a las Descripcion de mi libro-----------");
            Console.WriteLine();
            Console.WriteLine($"Titulo: {titulo}");
            Console.WriteLine($"Autor: {autor}");
            Console.WriteLine($"Paginas: {paginas}");
        }

    }

}
