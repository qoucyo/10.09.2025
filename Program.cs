namespace IfAndElseNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Kirjuta enda vanus");

            //int age = int.Parse(Console.ReadLine());

            //if (age != null) 
            //{

            //    Console.WriteLine($"Sisestasid vanust {age}");

            //    ˇint 

            //}

            //else
            //{
            //    Console.WriteLine("Ei sisestanud vanust");
            //}

            string input = Console.ReadLine();
            bool isInt = int.TryParse(input, out int num);

            if (isInt)
            {
                Console.WriteLine($"Sisestasid enda vanuse: {num}");
            }
            else
            {
                Console.WriteLine("Ei sisestanud enda vanust");
            }

            Thread.Sleep(5000);
        }
    }
}
