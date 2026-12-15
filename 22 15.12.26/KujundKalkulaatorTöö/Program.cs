using System.Threading.Channels;

namespace KujundKalkulaatorTöö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.WriteLine("Millist meetodit soovid Välja kutsuda, kas Pyramid, Ristkülik, Ruut või Trapets?");
            string vastus = Console.ReadLine();

            if (vastus == "Pyramid")
            {
                Pyramid();
            }
            else if (vastus == "Ristkülik")
            {
                Ristkylik();
            }
            else if (vastus == "Ruut")
            {
                Ruut();
            }
            else if (vastus == "Trapets")
            {
                Trapets();
            }
            else
            {
                Console.WriteLine("Ühtegi meetodit ei kutsutud välja.");
            }
        }

        static void Pyramid()
        {
            Console.WriteLine("Loome tärnidest püramiidi: \n");
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Sisesta suurus: ");

            int i, j, n;

            n = Convert.ToInt32(Console.ReadLine());

            for (i = 0; i <= n; i++)
            {
                for (j = 1; j <= n - i; j++)
                {
                    Console.Write(" ");
                }
                for (j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
        }
        static void Ristkylik()
        {
            Console.WriteLine("Sisesta ristküliku kahe külje mõõdud");
            Console.WriteLine("Pikkus");
            double pikkus = double.Parse(Console.ReadLine());

            Console.WriteLine("Laius");
            double laius = double.Parse(Console.ReadLine());


            double Pindala = pikkus * laius;
            double Ümbermõõt = 2 * (pikkus + laius);
            
            Console.WriteLine("Ristküliku pindala on: " + Pindala);
            Console.WriteLine("Ristküliku ümbermõõt on: " + Ümbermõõt);
            

            for (int row = 0; row <= pikkus; row++)
            {
                for (int column = 0; column <= laius; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
            }
        }
        static void Ruut()
        {
            Console.WriteLine("Sisesta ruudu külje pikkus: ");
            double pikkus = double.Parse(Console.ReadLine());
            double pindala = pikkus * pikkus;
            double ümbermõõt = 4 * pikkus;
            for (int row = 0; row <= pikkus; row++)
            {
                for (int column = 0; column <= pikkus; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
            }

        }
        static void Trapets()
        {
            Console.WriteLine("Sisesta trapetsi 1. külg:");
            double kylg1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta trapetsi 2. külg:");
            double kylg2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta trapetsi 3. külg:");
            double kylg3 = double.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta trapetsi 4. külg:");
            double kylg4 = double.Parse(Console.ReadLine());

            double Pindala = (kylg1 + kylg2) * kylg3;
            double Ümbermõõt = kylg1 + kylg2 + kylg3 + kylg4;
            {
                Console.WriteLine("Trapetsi ümbermõõt on: " + Ümbermõõt);
                Console.WriteLine("Trapetsi pindala on: " + Pindala);
            }


        }
    }
}
