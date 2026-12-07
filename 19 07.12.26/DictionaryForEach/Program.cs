namespace DictionaryForEach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dictionary ja foreach");

            //var on muutuja
            var domains = new Dictionary<string, string>()
            {
                //kaks muutujat on siin, esimene on Key ja teine on väärtus
                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},
            };

            int i = 0;
            foreach (var domain in domains)
            {
                i++;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {i}");
            }
            int j = 0;
            foreach (var domain in domains)
            {
                j--;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {j}");
            }
        }
    }
}
