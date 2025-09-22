using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ud1_Ej6_AtracciónTerror
{
    public class Atraccion
    {
        public string nombre { get; set; }
        protected int edadMinima;
        protected int alturaMinima;
        double precio;

        public Atraccion(string nombre, double precio, int edadMinima, int alturaMinima)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.edadMinima = edadMinima;
            this.alturaMinima = alturaMinima;
        }

        bool AdmitirVisitante(int edad, int altura)
        {
            if (edad >= edadMinima || altura >= alturaMinima)
            {
                return true;
            } else
            {
                return false;
            }
        }
    }
}
