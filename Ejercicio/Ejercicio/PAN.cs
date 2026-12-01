using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{
    public class PAN
    {
        public string MyNombre { get; set; }
        public string MyTamanio { get; set; }
        public string MyTipo { get; set; }
        public double MyPrecio { get; set; }
        public bool MyDisponible { get; set; }
        public bool MyTostado { get; set; }
    
    public PAN(string minombre, string mitamanio, string mitipo, double miprecio, bool midisponible, bool mitostado)
        {
            MyNombre = minombre;
            MyTamanio = mitamanio;
            MyTipo = mitipo;
            MyPrecio = miprecio;
            MyDisponible = midisponible;
            MyTostado = mitostado;

        }
    } }