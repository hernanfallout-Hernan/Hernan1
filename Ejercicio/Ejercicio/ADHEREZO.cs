using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{
    public class ADHEREZO
    {
        public bool Disponible { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public string EsLight { get; set; }

        public ADHEREZO(bool disponible, string nombre, double precio, string eslight)
        {
            Disponible = disponible;
            Nombre = nombre;
            Precio = precio;
            EsLight = eslight;
        }
        public override string ToString()
        {
            string adherezo = $"Nombre{Nombre},Precio{Precio}";
            return adherezo;
        }
    }
}