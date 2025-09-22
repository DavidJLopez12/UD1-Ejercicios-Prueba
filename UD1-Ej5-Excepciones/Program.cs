using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_Ej5_Excepciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ruta de un archivo que se encuentra en 
            //el ejecutable /bin/debug
            string rutafichero;

            try
            {
                Console.WriteLine("Escribe el nombre del fichero a leer");
                rutafichero = Console.ReadLine();

                string fichero = File.ReadAllText(rutafichero);
                Console.WriteLine($"{fichero}");
               
            }
            catch(FileNotFoundException ex)
            {
                Console.WriteLine($"El fichero no se encuentra: {ex.Message}");
            }
            catch(UnauthorizedAccessException ex)
            {
                Console.WriteLine($"No tenemos permiso en el fichero: {ex.Message}");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error en el fichero: {ex.Message}");
            } finally
            {
                Console.WriteLine("Operación finalizada correctamente");
                Console.ReadKey();
            }
            

        }
    }
}
