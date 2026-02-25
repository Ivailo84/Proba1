namespace Remove
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Da se vavedat chisla v spisak s chikal i da se vsavede vtoro chislo s vtoro vavejdane i vsicki srestaniq da se triqt
            Console.WriteLine("Vavedi chisla ot klaviaturata");
            List<int> numbers = new List<int>();
            int input = int.Parse(Console.ReadLine());
            numbers.Add(75);
            numbers.Add(864);
            numbers.Add(456);
            numbers.Add(968);
            while (input != 0)
            {
                numbers.Add(input);
                input = int.Parse(Console.ReadLine());
            }
            Console.WriteLine(numbers);
            foreach (int item in numbers)
            {
                Console.Write($"{item} - ");

            }

        }
    }
}
