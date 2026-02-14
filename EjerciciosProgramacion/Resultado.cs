using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosProgramacion
{
    internal class Resultado
    {
        static void Main(String[] args)
        {
            Libro book1 = new Libro();
            book1.titulo = "Mil noches";
            book1.autor = "Jordi Novas";
            book1.paginas = 200;

            book1.MostrarInformacion();
            Console.ReadLine();
        }
    }
}
