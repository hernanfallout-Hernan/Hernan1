using CAFETERIA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA
{
    internal class PEDIDO
    { public int Id { get; set; }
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

       
    } }






