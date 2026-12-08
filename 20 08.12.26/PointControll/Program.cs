namespace PointControll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Mis on sinu punktid?");
            int punktid = int.Parse(Console.ReadLine());

            if (punktid >= 50)
            {
                Console.WriteLine("Tulemus: arvestatud");
            }
            else
            {
                Console.WriteLine("Tulemus: harjuta veel");
            }
        }
    }
}

    
