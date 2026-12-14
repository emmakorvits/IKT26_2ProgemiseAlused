namespace IfElseMethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Bike();
        }
        static void Bike()
        {
            string input = Console.ReadLine();
            Console.WriteLine("Kui tahad, siis kirjuta Bike");

            if (input == "Bike")
            {
                Console.WriteLine("See on Bike");
            }
            else
            {
                Console.WriteLine("See ei ole Bike");
            }
        }
    }
}
