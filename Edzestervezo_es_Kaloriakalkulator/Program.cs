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


            if (cel == 1)
            {
                hossz = 45;
                kaloria = 0.12;
            }
            else if (cel == 2)
            {
                hossz = 40;
                kaloria = 0.10;
            }
            else
            {
                hossz = 30;
                kaloria = 0.15;
            }


            int napok = 0;
            string napok_bekeres = "";

            while (true)
            {
                Console.Write("Hány napot szeretne edzeni a héten (1-7): ");
                napok_bekeres = Console.ReadLine();
                if (int.TryParse(napok_bekeres, out napok) && napok >= 1 && napok <= 7)
                {
                    break;
                }
                Console.WriteLine("1 és 7 közötti számot adjon meg!");
            }


            int[] erossegek = new int[napok];
            for (int i = 0; i < napok; i++)
            {
                string szint_bekeres = "";
                int szint = 0;
                while (true)
                {
                    Console.Write($"Adja meg a(z) {i + 1}. nap erősségi szintjét (1-5): ");
                    szint_bekeres = Console.ReadLine();
                    if (int.TryParse(szint_bekeres, out szint) && szint >= 1 && szint <= 5)
                    {
                        erossegek[i] = szint;
                        break;
                    }
                    Console.WriteLine("1 és 5 köztötti számot adjon meg!");
                }
            }




            double heti_edzes = 0;
            for (int i = 0; i < napok; i++)
            {
                double napi_edzes = hossz * (1 + 0.1 * erossegek[i]);
                heti_edzes += napi_edzes;
            }


            double kaloriamennyiseg = testsuly * heti_edzes * kaloria;

            Console.WriteLine();
            Console.WriteLine("......................................................");

            Console.WriteLine($"Név: {vezeteknev} {keresztnev}");

            Console.WriteLine($"Cél: {celok[cel - 1]}");

            Console.WriteLine($"Heti edzésidő: {heti_edzes:F2} perc");

            Console.WriteLine($"Heti elégetett kalória: {kaloriamennyiseg:F2} kcal");


            Console.ReadKey();
        }
    }
}
