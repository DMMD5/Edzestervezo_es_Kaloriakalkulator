using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edzestervezo_es_Kaloriakalkulator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string vezeteknev;
            string keresztnev;
            int testsuly = 0;
            int cel = 0;
            double hossz = 0;
            double kaloria = 0;
            string[] celok = { "Állóképesség fejlesztése", "Izomtömeg növelése", "Fogyás" };


            while (true)
            {
                Console.Write("Adja meg a vezetéknevét: ");
                vezeteknev = Convert.ToString(Console.ReadLine());
                if (char.IsUpper(vezeteknev[0]))
                {
                    break;
                }
                Console.WriteLine("A vezetéknévnek nagybetűvel kell kezdődnie!");
            }

            while (true)
            {
                Console.Write("Adja meg a keresztnevét: ");
                keresztnev = Convert.ToString(Console.ReadLine());
                if (char.IsUpper(keresztnev[0]))
                {
                    break;
                }
                Console.WriteLine("A keresztnévnek nagybetűvel kell kezdődnie!");
            }



            while (true)
            {
                Console.Write("Adja meg a testsúlyát (50kg - 120kg): ");
                string bemenet = Convert.ToString(Console.ReadLine());
                if (int.TryParse(bemenet, out testsuly) && testsuly >= 50 && testsuly <= 120)
                {
                    break;
                }
                Console.WriteLine("Hiba, a súlynak 50 és 120 kg-on belül kell lennie!");
            }



            Console.WriteLine("Cél: ");
            Console.WriteLine("1: Állóképesség fejlesztése");
            Console.WriteLine("2: Izomtömeg növelése");
            Console.WriteLine("3: Fogyás");
            string cel_bekeres = "";

            while (true)
            {
                Console.Write("Adja meg a célját (1-3): ");
                cel_bekeres = Convert.ToString(Console.ReadLine());
                if (int.TryParse(cel_bekeres, out cel) && cel >= 1 && cel <= 3)
                {
                    break;
                }
                Console.WriteLine("A cél csak 1, 2 és 3 lehet");
            }



        }
    }
}
