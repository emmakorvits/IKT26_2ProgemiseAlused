namespace DictionaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            var domains = new Dictionary<string, string>()

            {

                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},
            };

            Console.WriteLine("Sisesta riigikood");
            string code = Console.ReadLine();

            if (domains.ContainsKey(code))
            {
                Console.WriteLine("Riik on: " + domains[code]);
            }
            else
            {
                Console.WriteLine("Sellist riiki ei ole");
            }

            foreach (var domain in domains)
            {
                if (domain.Key == code)
                {
                    Console.WriteLine(domain.Value);
                }
            }
        }
    }
}
