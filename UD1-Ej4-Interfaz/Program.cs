using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_Ej4_Interfaz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ejemplo 1
            Car coche1 = new Car();
            coche1.Name = "Hyundai Tucson";

            coche1.TurnOn();

            //Ejemplo 2
            IVehicle motorbike1 = new Motorbike();
            Motorbike motorbike2 = new Motorbike();

            motorbike1.Name = "Suzuki";
            motorbike2.Name = "BMW";

            motorbike1.TurnOn();
            motorbike1.TurnOff();
           //Este método no es accesible motorbike1.Accelerate();

            motorbike2.TurnOn();
            motorbike2.TurnOff();
            motorbike2.Accelerate();



        }
    }
}
