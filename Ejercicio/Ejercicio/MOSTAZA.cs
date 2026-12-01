using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{
    public class MOSTAZA : ADHEREZO
    {
        public string TipoMostaza { get; set; }

        public MOSTAZA(bool disponible, string nombre, double precio, string eslight,string tipomostaza) :base(disponible,nombre,precio,eslight)
        {
            TipoMostaza = tipomostaza;
        }
        public override string ToString()
        {
            string mostaza = $"Nombre{Nombre},Precio{Precio}";
            return mostaza ;
        }
    }

}