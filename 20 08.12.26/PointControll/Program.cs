namespace PointControll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta enda nimi");
            string name = Console.ReadLine();

            if (name != "")
            {
                Console.WriteLine("Tere, " + name);
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine("tere, tundmatu! ERROR");
            }
        }
    }
}

    
