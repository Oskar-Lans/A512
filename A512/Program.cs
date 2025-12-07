using System;

namespace A512Yatsy
{
    class Program
    {
        static void Main(string[] args)
        {
            int tärningar = 7;
            int sidor = 8;
            int[] resultat = new int[tärningar];
            Random rnd = new Random();
            string input;
            int[] låsta = new int[tärningar];
            bool låst = false;
            bool gång1 = true;
            int olåsta = tärningar-1;

            while (olåsta < tärningar)
            {
              
                Console.SetCursorPosition(0,0); 
                Console.Write("Tärnings kast:");
                Console.SetCursorPosition(0, 1);
                for (int i = 0; i < tärningar; i++)
                {
                   
                    if (!gång1)
                    {
                        for (int j = 0; j < tärningar; j++)
                        {
                            if (låsta[j] != null)
                            {
                                if (i == låsta[j]-1)
                                {
                                    låst = true; 
                                }
                            }
                        }
                        if (!låst)
                        {
                            resultat[i] = rnd.Next(1, sidor + 1);

                        }
                        låst = false;
                    }
                    else
                    {
                        resultat[i] = rnd.Next(1, sidor + 1);
                        
                        gång1 = false;
                    }
                    Console.Write(resultat[i] + "   ");
                }
                Console.SetCursorPosition(0, 3);
                Console.Write("Täringar:");
                Console.SetCursorPosition(0, 4);
                for (int i = 0; i < tärningar; i++)
                {
                   
                    Console.Write((i+1) + "   ");
                }
                Console.SetCursorPosition(0, 6);
                Console.Write("Vilka vill du låsa? (ex: 1 3 5)");
               
                Console.SetCursorPosition(0, 8);
                Console.Write("Låsta:");
                Console.SetCursorPosition(0, 9);
                for(int i = 0; i < låsta.GetLength(0); i++)
                {
                    Console.Write(låsta[i] + "   ");
                }
                Console.SetCursorPosition(0, 7);
                input = Console.ReadLine();
                string[] tal = input.Split(' ');
                for (int i = 0; i < låsta.GetLength(0); i++)
                {
                    try
                    {
                        if (låsta[i] >= 0)
                        {
                            låsta[Int32.Parse(tal[i])-1] = Int32.Parse(tal[i]);
                        }
                    }
                    catch
                    {
                        //behövs ifall användaren inte skriver in något tal att låsa
                    }
                }
                olåsta = tärningar;
                for (int i = 0; i < låsta.GetLength(0); i++)
                {
                    if (låsta[i] <= 0)
                    {
                        olåsta--;
                    }
                }
                Console.Clear();
            }
            Console.WriteLine("Nu är alla tärningar låsta");

        }
    }
}