using System;

namespace Uppgift_5._12
{
    class Program
    {
        static int antalTärningar = 5;
        static int antalSidor = 6;

        static void Main(string[] args)
        {
            Random slump = new Random();

            int[] tärningar = new int[antalTärningar];
            bool[] låsta = new bool[antalTärningar];

            for (int i = 0; i < antalTärningar; i++)
            {
                tärningar[i] = slump.Next(1, antalSidor + 1);
            }

            while (true)
            {
                Console.WriteLine("Dina tärningar:");

                for (int i = 0; i < antalTärningar; i++)
                {
                    Console.WriteLine("Tärning " + (i + 1) + ": " + tärningar[i]);
                }

                bool allaLåsta = true;

                for (int i = 0; i < antalTärningar; i++)
                {
                    if (!låsta[i])
                    {
                        allaLåsta = false;
                    }
                }

                if (allaLåsta)
                {
                    break;
                }

                Console.WriteLine("Vilka tärningar vill du låsa?");
                Console.WriteLine("Skriv numren separerade med mellanslag:");

                string text = Console.ReadLine();
                string[] val = text.Split(' ');

                foreach (string nummer in val)
                {
                    int index = int.Parse(nummer) - 1;

                    if (index >= 0 && index < antalTärningar)
                    {
                        låsta[index] = true;
                    }
                }

                for (int i = 0; i < antalTärningar; i++)
                {
                    if (!låsta[i])
                    {
                        tärningar[i] = slump.Next(1, antalSidor + 1);
                    }
                }
            }

            Console.WriteLine("Alla tärningar är låsta!");
        }
    }
}