using CAFETERIA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA
{
    internal class PEDIDO
    {
        public int Id { get; set; }
        List<BEBIDA> Bebidas = new List<BEBIDA>();
        CLIENTE Cliente = new CLIENTE();
        public DateTime fecha = new DateTime();
        public string MetodoPago { get; set; }

        internal PEDIDO(int id, string metodopago, CLIENTE clientes)
        {
            Id = id;
            MetodoPago = metodopago;
            fecha = DateTime.Now;
            Cliente = clientes;
        }
        public void Agregarbebidas(BEBIDA bebida)
        {
            Bebidas.Add(bebida);
        }

        //metodo para calcular el total del pedido
        public decimal CalcularTotal()
        {
            decimal total = 0;
            foreach (BEBIDA bebida in Bebidas)
            {
                total += bebida.CalcularPrecio();
            }
            return total;
        }
        //1- Agregar la sobreescritura tostring a pedido para que se vea un pedido completo con su precio total, con las bebidas

        public override string ToString()
        {
            
            string listadostring = "";
            foreach (BEBIDA bebida1 in Bebidas)
            {
                listadostring += bebida1 + "/n";
            }
            string caracteristicas = $"Id{Id},MetodoPago{MetodoPago},Fecha{fecha},Cliente{Cliente},Listado de bebidas{listadostring},PrecioTotal{CalcularTotal()}";
           return caracteristicas ;

           
        }

    }
}
    






