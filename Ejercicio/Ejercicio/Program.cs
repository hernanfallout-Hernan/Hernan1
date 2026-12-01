using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CARRITO carrito1 = new CARRITO();

            PANCHO miPancho = carrito1.ArmarPanchoConUsuario();


            Console.WriteLine("\n" + miPancho.ToString());


            double total = carrito1.CalcularTotalCarrito();
            Console.WriteLine($"Precio total: ${total}");

            Console.ReadKey();
        }

    }
}
