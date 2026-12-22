using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA
{
    abstract class BEBIDA
    {
        public decimal Precio { get; set; }
        public string Tipo { get; set; }
        public string Nombre { get; set; }

        public abstract decimal CalcularPrecio();


        public BEBIDA(decimal precio, string tipo, string nombre)
        {
            Precio = precio;
            Tipo = tipo;
            Nombre = nombre;


        }
        public BEBIDA()
        {
            
        }
    }
}
