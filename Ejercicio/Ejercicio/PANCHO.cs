using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace Ejercicio
{
    public class PANCHO
    {
        public PAN MyPan { get; set; }
        public SALCHICHA MySalchicha { get; set; }
        public List<TOPPING> MyToppings { get; set; }
        public List<ADHEREZO> MyAdherezos { get; set; }

        public PANCHO(PAN mipan, SALCHICHA salchicha, List<TOPPING> topping, List<ADHEREZO> adherezo)
        {
            MyPan = mipan;
            MySalchicha = salchicha;
            MyToppings = topping ?? new List<TOPPING>();
            MyAdherezos = adherezo ?? new List<ADHEREZO>();
        }

        public double CalcularPrecio()
        {
            double total = 0;

            if (MyPan != null)
                total += MyPan.MyPrecio;

            if (MySalchicha != null)
                total += MySalchicha.Precio;

            if (MyToppings != null)
            {
                foreach (var t in MyToppings)
                {
                    total += t.MyPrecio;
                }
            }

            if (MyAdherezos != null)
            {
                foreach (var a in MyAdherezos)
                {
                    total += a.Precio;
                }
            }

            return total;

        }
        public override string ToString()
        {
            return $"Pan: {MyPan.MyNombre} | Salchicha: {MySalchicha.Nombre} | Toppings: {MyToppings.Count} | Adherezos: {MyAdherezos.Count} -> Subtotal: ${CalcularPrecio()}";
        }
    }
}

