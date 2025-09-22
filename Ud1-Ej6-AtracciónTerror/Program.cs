using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ud1_Ej6_AtracciónTerror
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio = 5.5;
            int edad;
            int altura;
            int edadMinima = 14;
            int alturaMinima = 130;
            int miedo = 8;

            Console.WriteLine("CASA DEL TERROR DE LA FERIA DE CORDOBA");
            Console.WriteLine("--------------------------------------");

            Console.WriteLine("Escribe la edad del visitante");
            edad = Convert.ToInt32(Console.ReadLine());

            while( edad < edadMinima)
            {
                Console.WriteLine("Edad no valida, introduzca una edad igual o mayor a 14");
                edad = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Escribe la altura del visitante");
            altura = Convert.ToInt32(Console.ReadLine());

            while (altura < alturaMinima)
            {
                Console.WriteLine("Edad no valida, introduzca una altura igual o mayor a 130");
                altura = Convert.ToInt32(Console.ReadLine());
            }

            CasaDelTerror c = new CasaDelTerror("Casa del Terror!", precio, edadMinima, alturaMinima, miedo);

            bool admitido = c.AdmitirVisitante(edad, altura);

            if(admitido)
            {
                Console.WriteLine($"{c.nombre}, preparate para un nivel de miedo {miedo}");
            }
        }
    }
}
