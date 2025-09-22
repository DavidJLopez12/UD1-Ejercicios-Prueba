using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_Ej4_Interfaz
{
    public class Car : IVehicle
    {
        public string Name { get ; set ; }

        public void TurnOff()
        {
            Console.WriteLine($"Coche {Name} parando.");
        }

        public void TurnOn()
        {
            Console.WriteLine($"Coche {Name} arrancando.");

        }
    }
}
