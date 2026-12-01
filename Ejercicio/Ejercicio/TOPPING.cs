using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{
    public class TOPPING
    {
        public string MyNombre { get; set; }
        public double MyPrecio { get; set; }
        public bool MyDisponibilidad { get; set; }
        public int MyCantidad { get; set; }
    
    public TOPPING(string minombre, double miprecio, bool midisponibilidad, int micantidad)
        {
            MyNombre = minombre;
            MyPrecio = miprecio;
            MyDisponibilidad = midisponibilidad;
            MyCantidad = micantidad;
        }
    } }