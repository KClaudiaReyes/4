using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary < int , string> ciudades = new Dictionary < int , string> ();

            ciudades.Add(10,"Ciudadd de Mexico");
            ciudades.Add(20,"ciudad de Guatemala");
            ciudades.Add(45, "Buenos Aires");
            ciudades.Add(78, " Madrid");

            int Buscar = 78;

            if (ciudades.ContainsKey(Buscar))
            {
                string cuidad = ciudades[Buscar];
                Console.WriteLine("La cuidad con el codigo: " + Buscar + " es: " + cuidad);
            }
            else
            {
                Console.WriteLine(" no existe ninguna cuidad registrada coon ese codigo");
            }

                


        }
    }
}
