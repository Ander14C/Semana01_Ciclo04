using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaSimple
    {
        //Datos que vamos a guardar
        public Nodo primero = null;

        public void Insertar(string d)
        {
            //1. Crear un nuevo Nodo
            Nodo nuevo = new Nodo();
            nuevo.dato = d;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                //Ubicar al ultimo
                Nodo temp = primero;

                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                //temp es el ultimo elemento
                temp.sig = nuevo;
            }
        }
        public void mostrar()
        {
            //Creamos un nodo auxiliar que comienza en el primer nodo de la lista
            Nodo temp = primero;

            //Recorremos la lista mientras no lleguemos al final (null)
            while (temp != null)
            {
                //Se muestra el dato del nodo actual en consola (dato)
                Console.WriteLine(temp.dato);

                //Se avanza al siguiente Nodo de la lista
                temp = temp.sig;
            }
        }
        public void buscar(string busqueda)
        {

            Nodo temp = primero;

            while (temp != null)
            {
                if (temp.dato.ToLower() == busqueda.ToLower())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Elemento encontrado xd");
                    return;
                }
                temp = temp.sig;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Elemento no encontrado :c");
        }
        public void Eliminar(string busqueda)
        {
            Nodo temp = primero;
            Nodo ant = null;

            while (temp != null)
            {
                if (temp.dato.ToLower() == busqueda.ToLower())
                {
                    //Eliminar (Descolar)
                    if (ant == null) //primero==temp
                    {
                        primero = temp.sig;
                    }
                    else
                    {
                        Console.WriteLine("Fue eliminado xd");
                        ant.sig = temp.sig;
                    }
                    return;
                }
                ant = temp;
                temp = temp.sig;
            }
            Console.WriteLine("Elemento no encontrado :c");
        }
    }
}
