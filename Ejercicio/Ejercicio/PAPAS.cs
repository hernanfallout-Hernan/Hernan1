using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{
    public class PAPAS : TOPPING
    {
        public string MyCorte { get; set; }
        public bool MyCrocante { get; set; }

        public PAPAS(string minombre, double miprecio, bool midisponibilidad, int micantidad, string corte, bool crocante):base(minombre, miprecio, midisponibilidad,micantidad)
        {
            MyCorte = corte;
            MyCrocante = crocante;
        }
    }
}