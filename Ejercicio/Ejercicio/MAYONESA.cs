using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{
    public class MAYONESA : ADHEREZO
    {
        public bool ConLimon { get; set; }

        public MAYONESA(bool disponible, string nombre, double precio, string eslight,bool conlimon) : base(disponible,nombre,precio,eslight)
        {
            ConLimon = conlimon;
        }
        public override string ToString()
        {
            string mayonesa = $"Nombre{Nombre},Precio{Precio}";
            return mayonesa;
        }
    }
}
