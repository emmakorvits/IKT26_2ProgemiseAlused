namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            //kutsume meetodi nimega FileWordReader välja
            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;
            int OrderNumber = 1;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Downloads/luuletus.txt"))
                {
                    while(sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        int MarkNumber = line.Count();
                        Console.WriteLine(OrderNumber + " " + line + " " + MarkNumber);

                        OrderNumber++;
                    }
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }
            Console.WriteLine();
        }
    }
}
