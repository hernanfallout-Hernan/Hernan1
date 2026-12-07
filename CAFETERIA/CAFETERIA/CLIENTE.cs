using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA
{
    internal class CLIENTE
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public string Beber(BEBIDA x)

        {
            string bebida = "estoy bebiendo" + x.Nombre;
            return bebida;
          }
    }

}
