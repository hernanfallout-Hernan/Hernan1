using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace CAFETERIA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1 - Cafe Grande y frio");
            Console.WriteLine("2 - Cafe chico y frio");
            Console.WriteLine("3 - Cafe Grande y caliente");
            Console.WriteLine("4 - Cafe Chico y caliente");
            Console.Write("Elija una opcion: ");

            int opcion = int.Parse(Console.ReadLine());
            BEBIDA bebida = null;
            bool opcionValida = false;

            switch (opcion)
            {
                case 1:
                    CAFE cafe1 = new CAFE();
                  
                    cafe1.Nombre = "Cafe Grande y frio";
                    cafe1.Tipo = "Cafe";
                    cafe1.Tamaño = "Grande";
                    cafe1.Temperatura = "Frio";
                    bebida = cafe1;
                    opcionValida = true;
                    break;

                case 2:
                    CAFE cafe2 = new CAFE();
                    
                    cafe2.Nombre = "Cafe chico y frio";
                    cafe2.Tipo = "Cafe";
                    cafe2.Tamaño = "Chico";
                    cafe2.Temperatura = "Frio";
                    bebida = cafe2;
                    opcionValida = true;
                    break;

                case 3:
                    CAFE cafe3 = new CAFE();
                  
                    cafe3.Nombre = "Cafe Grande y caliente";
                    cafe3.Tipo = "Cafe";
                    cafe3.Tamaño = "Grande";
                    cafe3.Temperatura = "Caliente";
                    bebida = cafe3;
                    opcionValida = true;
                    break;

                case 4:
                    CAFE cafe4 = new CAFE();
                  
                    cafe4.Nombre = "Cafe Chico y caliente";
                    cafe4.Tipo = "Cafe";
                    cafe4.Tamaño = "Chico";
                    cafe4.Temperatura = "Caliente";
                    bebida = cafe4;
                    opcionValida = true;
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

            if (opcionValida == true)
            {
                decimal precio = bebida.CalcularPrecio();
                Console.WriteLine("Bebida: " + bebida.Nombre);
                Console.WriteLine("Precio: $" + precio);
            }
        }
    }
}
