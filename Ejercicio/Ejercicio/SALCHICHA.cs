using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{
    public class SALCHICHA
    {
        public string Tipo { get; set; }
        public string Tamanio { get; set; }
        public double Precio { get; set; }
        public string Nombre { get; set; }


        public SALCHICHA(string tipo, string tamanio, double precio, string nombre)
        {
            Tipo = tipo;
            Tamanio = tamanio;
            Precio = precio;
            Nombre = nombre;
        }
        public override string ToString()
        {
            string salchicha = $"Tipo{Tipo},Tamaño{Tamanio},Precio{Precio}";
            return salchicha;
        }

    }
}