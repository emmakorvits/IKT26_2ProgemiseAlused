namespace forCircle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ring");
            Console.WriteLine("Enter radius: ");

            
            double thickness = 0.4;
            string symbol = "*";
            double radius = double.Parse(Console.ReadLine());
            double roundRadius = radius * 2;
            double pindala = Math.PI * (radius * radius);
            double ümbermõõt = 2 * (Math.PI * roundRadius);


            Console.WriteLine("Ringi pindala: " + pindala * Math.PI);
            Console.WriteLine("Ringi diameeter: " + radius);
            Console.WriteLine("Ringi ümbermõõt: " + ümbermõõt);

            do
            {
                Console.WriteLine("Please enter radius again: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be a positive number");
                }
            } while (radius <= 0);

            Console.WriteLine();
            double rIn = radius - thickness, rOut = radius + thickness;

            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < rOut; x+= 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= rOut * rOut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
