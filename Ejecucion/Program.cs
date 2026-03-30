using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaSimple ls = new ListaSimple();
            ls.Insertar("Antony");
            ls.Insertar("Juan");
            ls.Insertar("Maria");
            ls.Insertar("Carlos");
           
            ls.mostrar();
            Console.WriteLine("");

            ls.buscar("Maria");
            Console.WriteLine("");
            ls.Eliminar("Juan");
            ls.mostrar();
            Console.ReadKey();
        }
    }
}
