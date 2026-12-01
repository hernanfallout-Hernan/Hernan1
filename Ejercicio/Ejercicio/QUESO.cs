using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{
    public class QUESO : TOPPING
    {
        public string MyTipo { get; set; }

        public QUESO(string minombre, double miprecio, bool midisponibilidad, int micantidad, string tipo): base(minombre,miprecio, midisponibilidad,micantidad)
        {
            MyTipo = tipo;
        }
    }
}