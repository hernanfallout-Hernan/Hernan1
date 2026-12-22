using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA
{
    internal class CAFE : BEBIDA
    {
        public CAFE(decimal precio, string tipo, string nombre)
        : base(precio, tipo, nombre)
        {

        }
        public CAFE()
        {
            
        }
        public CAFE(int nivelsabor,string tamaño,string temperatura,decimal precio, string tipo, string nombre) : base(precio, tipo, nombre)
        {
            NivelSabor= nivelsabor;
            Tamaño = tamaño;
            Temperatura= temperatura;
        }
     

        public int NivelSabor { get; set; }
        public string Tamaño { get; set; }
        public string Temperatura { get; set; }

        public override decimal CalcularPrecio()
        {
            decimal PrecioTotal = Precio + CalcularTamaño() + CalcularTemperatura();
            return PrecioTotal;

        }
        public int CalcularTamaño()
        {
            if (Tamaño == "Grande")
                return 2000;
            else
                return 1000;
        }
        public int CalcularTemperatura()
        {
            if (Temperatura == "Frio")
                return 1000;
            else
                return 2000;
        }
        public override string ToString()
        {
            string Cafe = $"Nombre{Nombre},Precio{Precio}, Temperatura{Temperatura},Tamaño{Tamaño}";
            return Cafe;

        }

    }
}
