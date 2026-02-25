namespace PregovorMasiv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            
            int[] numbers  = new int[5];
            string[] imena = new string[13];
            numbers = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            for (int i = 0; i < imena.Length; i++)
            {
                Console.WriteLine(imena[i]);
            }

            Console.WriteLine(string.Join(" , ", numbers));

            for (int index = 0; index <= numbers.Length; index++)
            {
                Console.WriteLine($"{index} , {numbers[index]}");
            }
            
            foreach (int it in numbers) 
            {
                Console.WriteLine(it);
            }




        }
    }
}
