using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ud1_Ej6_AtracciónTerror
{
    public class CasaDelTerror : Atraccion
    {

        
        public CasaDelTerror(string nombre, double precio, int edadMinima, int alturaMinima, int nivelDeMiedo) : base(nombre, precio, edadMinima, alturaMinima)
        {
            
        }

        public bool AdmitirVisitante(int edad, int altura)
        {
          
            bool admitido = edad >= edadMinima && altura >= alturaMinima;
            if (admitido)
            {
                Console.WriteLine("El visitante puede disfrutar de la casa del terror");
            }
            else
            {
                Console.WriteLine("El visitante no puede disfrutar de la casa del terror");
            }
            return admitido;
        }
    }

    
}
