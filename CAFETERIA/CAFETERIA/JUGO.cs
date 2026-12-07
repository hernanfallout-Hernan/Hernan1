using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA
{
    internal class JUGO:BEBIDA
    {
        public string Sabor {  get; set; }

        public override decimal CalcularPrecio()
        { decimal precioTotal = Precio + CalcularSabor();
            return precioTotal;
                }
        public int CalcularSabor()
        { if (Sabor == "Multifruta")
                return 3000;
            else
            if (Sabor == "Naranja")
                return 1500;
            else
                return 2200;
                }
    }
}
