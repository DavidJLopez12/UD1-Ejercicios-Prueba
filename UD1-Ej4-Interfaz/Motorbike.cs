using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_Ej4_Interfaz
{
    public class Motorbike : IVehicle
    {
        public string Name { get; set; }

        public void TurnOff()
        {
            Console.WriteLine($"La moto {Name} está parando");
        }

        public void TurnOn()
        {
            Console.WriteLine($"La moto {Name} está arrancando");

        }

        //A parte de los métodos de la interfaz, podemos crear
        // nuestros propios metodos
        public void Accelerate()
        {
            Console.WriteLine($"La moto {Name} está acelerando");
        }
    }
}
