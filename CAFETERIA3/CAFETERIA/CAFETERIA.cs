using CAFETERIA;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace CAFETERIA
{
    internal class CAFETERIA
    {
        private List<PEDIDO> Pedidosdeldia = new List<PEDIDO>();

        public Dictionary<int, BEBIDA> Bebidas = new Dictionary<int, BEBIDA>
        {
            { 1, new CAFE( 1,"Grande", "Frio",15000,"tipo1","big cafe") },
            { 2, new CAFE(2,"Grande", "Caliente",15000,"tipo2","big hot cafe") },
            { 3, new CAFE(3,"Chico", "Frio",10000,"tipo3", "little cold cafe") },
            { 4, new CAFE(4,"Chico", "Caliente",12000,"tipo4","little hot cafe") },
            { 5, new JUGO("Multifruta",12000, "tipo5", "Multijugo") },
            { 6, new JUGO("Naranja",12000,"tipo6","Naranju") },
            { 7, new JUGO("otra fruta",12000,"tipo7","frutal") }
        };
        

        public PEDIDO realizarpedido(int Id, string MetodoPago, CLIENTE Clientes, List<BEBIDA> Bebidas)
        {
            PEDIDO nuevopedido = new PEDIDO(Id, MetodoPago, Clientes);

            foreach (BEBIDA bebida1 in Bebidas)
            {
                nuevopedido.Agregarbebidas(bebida1);
            }

            Pedidosdeldia.Add(nuevopedido);
           

            return nuevopedido;
        }
            public string MostrarPedidosRealizados()
        {
            Console.WriteLine("========= PEDIDOS REALIZADOS =========");

            string total = "";
            foreach (PEDIDO pedido in Pedidosdeldia)
            {

                total += pedido.ToString()+"/n";
               
            }
            return total;
        }
        //metodo para mostrar el menu de bebidas
        
        public string MostrarMenu()
        {
            string menu = "========= MENU DE BEBIDAS =========\n";
            foreach (var bebida in Bebidas)
            {
                menu+=($"{bebida.Key} - {bebida.Value.Nombre} - Precio: {bebida.Value.CalcularPrecio()}\n");
            }
            return menu;
        }
       // 3- MostrarPedidosRealizados() tiene que retornar un string no hace console
    }
}
