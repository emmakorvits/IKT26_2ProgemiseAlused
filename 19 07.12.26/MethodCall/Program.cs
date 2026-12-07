namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Saad valida enda meetodi, kui sisestad numbri");

            int valik = 0;

            while (valik != 5)
            {
                Console.WriteLine("\n===== MENÜÜ ====");
                Console.WriteLine("1. For loop");
                Console.WriteLine("2. While loop");
                Console.WriteLine("3. Liitmine");
                Console.WriteLine("4. Vanuse küsimine");
                Console.WriteLine("5. Välju programmist");
                Console.Write("Sisesta oma valik: ");
                valik = Convert.ToInt32(Console.ReadLine());

                if (valik == 1)
                {
                    ForLoop();
                }
                else if (valik == 2)
                {
                    WhileLoop();
                }
                else if (valik == 3)
                {
                    Liitmine();
                }
                else if (valik == 4)
                {
                    Vanus();
                }
                else if (valik == 5)
                {
                    Console.WriteLine("Programm lõpetatud!");
                }
                else
                {
                    Console.WriteLine("Vale valik! Proovi uuesti.");
                }
            }
        }

        // 1. For loop meetod
        static void ForLoop()
        {
            Console.WriteLine("\nFor loop:");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
        }

        // 2. While loop meetod
        static void WhileLoop()
        {
            Console.WriteLine("\nWhile loop:");

            int i = 1;

            while (i <= 10)
            {
                Console.WriteLine(i);
                i++;
            }
        }

        // 3. Liitmise meetod
        static void Liitmine()
        {
            Console.WriteLine("\nSisesta esimene number:");
            int arv1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Sisesta teine number:");
            int arv2 = Convert.ToInt32(Console.ReadLine());

            int summa = arv1 + arv2;

            Console.WriteLine("Vastus on: " + summa);
        }

        // 4. Vanuse küsimise meetod
        static void Vanus()
        {
            Console.WriteLine("\nKui vana sa oled?");
            int vanus = Convert.ToInt32(Console.ReadLine());

            if (vanus >= 18)
            {
                Console.WriteLine("Sa oled täisealine.");
            }
            else
            {
                Console.WriteLine("Sa oled alaealine.");
            }
        }
    }
}
