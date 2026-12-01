using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ejercicio
{

    public class CARRITO
    {
        private List<PANCHO> panchos;

        public CARRITO()
        {
            panchos = new List<PANCHO>();
        }

        public Dictionary<int, ADHEREZO> MenuAdherezo = new Dictionary<int, ADHEREZO>()
    {
        { 1, new MAYONESA(true, "Mayo", 4000, "Light", true) },
        { 2, new MAYONESA(true, "SuperM", 4500, "nolight", true) },
        { 3, new MOSTAZA(true, "Most", 3800, "Light", "picante") },
        { 4, new MOSTAZA(true, "Heavy", 6000, "nolight", "superPicante") },
    };

        public Dictionary<int, TOPPING> MenuTopping = new Dictionary<int, TOPPING>()
    {
        { 1, new QUESO("ConQueso", 3800, true, 3, "Cheddar") },
        { 3, new PAPAS("ConPapas", 3900, true, 4, "acanalado", true) },
    };

        public Dictionary<int, SALCHICHA> MenuSalchicha = new Dictionary<int, SALCHICHA>()
    {
        { 1, new SALCHICHA("Super", "Largo", 3500,"superlarge") },
    };

        public Dictionary<int, PAN> MenuPan = new Dictionary<int, PAN>()
    {
        { 1, new PAN("Premiun", "Largo", "Seco", 4000, true, true) },
    };

        public PANCHO CrearPancho(List<ADHEREZO> adherezos, List<TOPPING> toppings, PAN pan, SALCHICHA salchicha)
        {
            return new PANCHO(pan, salchicha, toppings, adherezos);
        }

        public void AgregarAlCarrito(PANCHO pancho)
        {
            panchos.Add(pancho);
        }

        public PANCHO ArmarPanchoConUsuario()
        {
            
            Console.WriteLine("--- ELEGÍ EL PAN ---");
            foreach (var p in MenuPan) Console.WriteLine($"[{p.Key}] {p.Value.MyNombre} - ${p.Value.MyPrecio}");
            int idPan;
            while (!int.TryParse(Console.ReadLine(), out idPan) || !MenuPan.ContainsKey(idPan))
                Console.WriteLine("Opción inválida, elegí un número de la lista:");
            PAN pan = MenuPan[idPan];

            
            Console.WriteLine("\n--- ELEGÍ LA SALCHICHA ---");
            foreach (var s in MenuSalchicha) Console.WriteLine($"[{s.Key}] {s.Value.Nombre} - ${s.Value.Precio}");
            int idSalchicha;
            while (!int.TryParse(Console.ReadLine(), out idSalchicha) || !MenuSalchicha.ContainsKey(idSalchicha))
                Console.WriteLine("Opción inválida, elegí un número de la lista:");
            SALCHICHA salchicha = MenuSalchicha[idSalchicha];

         
            Console.WriteLine("\n--- ELEGÍ TOPPINGS (ej: 1,3 o 0 para ninguno) ---");
            foreach (var t in MenuTopping) Console.WriteLine($"[{t.Key}] {t.Value.MyNombre} - ${t.Value.MyPrecio}");
            List<TOPPING> toppings = new List<TOPPING>();
            foreach (string op in Console.ReadLine().Split(','))
            {
                if (int.TryParse(op.Trim(), out int id) && MenuTopping.ContainsKey(id))
                    toppings.Add(MenuTopping[id]);
            }

        
            Console.WriteLine("\n--- ELEGÍ ADHEREZOS (ej: 1,4 o 0 para ninguno) ---");
            foreach (var a in MenuAdherezo) Console.WriteLine($"[{a.Key}] {a.Value.Nombre} - ${a.Value.Precio}");
            List<ADHEREZO> adherezos = new List<ADHEREZO>();
            foreach (string op in Console.ReadLine().Split(','))
            {
                if (int.TryParse(op.Trim(), out int id) && MenuAdherezo.ContainsKey(id))
                    adherezos.Add(MenuAdherezo[id]);
            }

            PANCHO nuevoPancho = CrearPancho(adherezos, toppings, pan, salchicha);
            AgregarAlCarrito(nuevoPancho);
            return nuevoPancho;
        }

        public double CalcularTotalCarrito()
        {
            double total = 0;
            foreach (var pancho in panchos)
            {
                
                total += pancho.CalcularPrecio();
            }
            return total;
        }

        public void VaciarCarrito()
        {
            panchos.Clear();
        }
    }
}


