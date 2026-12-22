using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA
{
    internal class JUGO : BEBIDA
    {
        public string Sabor { get; set; }

        public JUGO(string sabor, decimal precio, string tipo, string nombre) : base(precio, tipo, nombre)
        {
            Sabor = sabor;
        }
        public JUGO()
        {
            
        }

        public override decimal CalcularPrecio()
        {
            decimal precioTotal = Precio + CalcularSabor();
            return precioTotal;
        }
        public int CalcularSabor()
        {
            if (Sabor == "Multifruta")
                return 3000;
            else
                if (Sabor == "Naranja")
                    return 1500;
                else
                    return 2200;
        }

        public override string ToString()
        {
            string Jugo = $"Nombre{Nombre},Precio{Precio}, Sabor{Sabor}";
            return Jugo;

        }
    }
}
