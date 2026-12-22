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
            CAFETERIA cafeteria = new CAFETERIA();
            Console.WriteLine("Bienvenido a la Cafeteria");

            bool pedidoRealizado = false;

            while (!pedidoRealizado)
            {
                List<BEBIDA> bebidasSeleccionadas = new List<BEBIDA>();
                bool seguir = true;

                while (seguir)
                {
                    Console.WriteLine();
                    Console.WriteLine(cafeteria.MostrarMenu());
                    Console.Write("Ingrese una opcion (1-7): ");

                    string entradaOpcion = Console.ReadLine();
                    int opcion = 0;
                    bool esNumero = int.TryParse(entradaOpcion, out opcion);

                    BEBIDA bebida = null;
                    bool opcionValida = false;

                    if (esNumero && cafeteria.Bebidas.ContainsKey(opcion))
                    {
                        switch (opcion)
                        {
                            case 1:
                            case 2:
                            case 3:
                            case 4:
                                bebida = cafeteria.Bebidas[opcion] as CAFE;
                                break;
                            case 5:
                            case 6:
                            case 7:
                                bebida = cafeteria.Bebidas[opcion] as JUGO;
                                break;
                            default:
                                bebida = null;
                                break;
                        }

                        if (bebida != null)
                        {
                            opcionValida = true;
                        }
                    }

                    if (opcionValida)
                    {
                        decimal precioUnitario = bebida.CalcularPrecio();
                        bebidasSeleccionadas.Add(bebida);
                        Console.WriteLine("Bebida: " + bebida.Nombre + " - Precio: $" + precioUnitario);
                    }
                    else
                    {
                        Console.WriteLine("Opcion no valida.");
                    }

                    Console.Write("Quiere agregar otra bebida? (0 no / 1 si): ");
                    string respuestaSeguir = Console.ReadLine();
                    if (respuestaSeguir == "1")
                    {
                        seguir = true;
                    }
                    else
                    {
                        seguir = false;
                    }
                }

                Console.WriteLine("Ingrese su nombre:");
                string nombreCliente = Console.ReadLine();

                Console.WriteLine("Ingrese su metodo de pago:");
                string metodoPago = Console.ReadLine();

                Console.WriteLine("Ingrese su ID de cliente:");
                string entradaId = Console.ReadLine();
                int idCliente = 0;
                int.TryParse(entradaId, out idCliente);

                decimal totalPedido = 0;
                Console.WriteLine();
                Console.WriteLine("Resumen del pedido de " + nombreCliente + " (ID: " + idCliente + "):");

                foreach (BEBIDA item in bebidasSeleccionadas)
                {
                    decimal precioItem = item.CalcularPrecio();
                    totalPedido += precioItem;
                    Console.WriteLine("- " + item.Nombre + ": $" + precioItem);
                }

                Console.WriteLine("Metodo de pago: " + metodoPago);
                Console.WriteLine("Cantidad de bebidas: " + bebidasSeleccionadas.Count);
                Console.WriteLine("Total a pagar: $" + totalPedido);

                // Aca se crea el objeto PEDIDO con (nombreCliente, metodoPago, idCliente, bebidasSeleccionadas, totalPedido)
                // y se agrega a cafeteria.Pedidosdeldia.

                Console.Write("Siguiente cliente? (0 no / 1 si): ");
                string respuestaSiguiente = Console.ReadLine();
                if (respuestaSiguiente == "1")
                {
                    pedidoRealizado = false;
                }
                else
                {
                    pedidoRealizado = true;
                }
            }

            Console.WriteLine();
            Console.WriteLine(cafeteria.MostrarPedidosRealizados());
        }
    }
}
//4- Validar la opcion de la bebida en program

