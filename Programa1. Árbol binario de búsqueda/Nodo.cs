using System;
using System.Collections.Generic;
using System.Text;

namespace Programa1_Arbol
{
    public class Nodo
    {
        public int Dato;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int dato)
        {
            Dato = dato;
            Izquierdo = null;
            Derecho = null;
        }
    }
}
