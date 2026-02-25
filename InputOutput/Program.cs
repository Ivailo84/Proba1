namespace InputOutput
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            numbers.Add(5);
            numbers.Add(10);
            numbers.Add(6);
            numbers.Add(12);
            numbers.Add(13);
            //Console.WriteLine(numbers.Count);
            numbers.Insert(1, 11);
            numbers.Insert(4, 7);
            numbers.Insert(5, 9);
            numbers.Insert(3, 2);
            //Console.WriteLine(numbers.Count);

            //foreach (var item in numbers)
            //{
            //    Console.WriteLine(item);

            //}
            for (int index = 0; index <= numbers.Count; index++)
            {
                Console.WriteLine($"{index}-------->{numbers[index]}");
            }




        }
    }
}
