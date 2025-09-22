using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_Ej4_Interfaz
{
    public interface IVehicle
    {
        //Propiedades
        string Name { get; set; }

        //Métodos
        void TurnOn();

        void TurnOff();
    }
}
