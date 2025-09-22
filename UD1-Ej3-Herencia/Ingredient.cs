using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_Ej3_Herencia
{
    public class Ingredient
    {
        //Propiedades 
        public string Name { get; set; }
        public double Count { get; set; }

        public Ingredient (String name, Double count)
        {
            Name = name;
            Count = count;
        } 
        //Metodo de Preparación

        public virtual void makeFood()
        {
            Console.WriteLine($"Preparando {Count} gramos de {Name} ");
        }
    }
}
