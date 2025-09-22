using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_Ej2_Clases
{
    public class Person
    {

        //Variables o Propiedades 
        private string name;
        private int salary;

        public string Name { get; set; }
        public int Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                {
                    salary = 0;
                }
                else
                {
                    salary = value;
                }
            }
        }

        //Metodos

        public Person()
        {
            name = "Juan";
            salary = 1500;
        }

        public int getSalary()
        {
            return this.salary;
        }


        public void MostrarInformacion()
        {
            Console.WriteLine($"Nombre de la persona: {Name} y su salario {Salary}");
        }
    }
}
