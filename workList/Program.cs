namespace workList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = Console.ReadLine().//new List<int>();
                                                   Split().
                                                   Select(int.Parse).
                                                   ToList();
            //actions
            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] % 2 == 0)
                {
                    Console.WriteLine(i);
                }

            }
            //foreach (int charvenokvadrat4e in numbers)
            //{
            //    if (charvenokvadrat4e % 2 == 0)
            //    {
            //        Console.WriteLine(charvenokvadrat4e);

            //    }
               

            //}
            int negativecount = 0;
            int positivecount = 0 ;
          
            foreach (int raketa in numbers)
            {
                
                if(raketa < 0)
                {
                    Console.WriteLine(raketa);
                    negativecount++;
                }
                if (raketa > 0)
                {
                    Console.WriteLine(raketa);
                    positivecount++;
                }
                if(raketa % 3 == 0)
                {
                    Console.WriteLine(raketa);
                }
                Console.WriteLine($"Otricatelnite chisla sa: {negativecount}");
                Console.WriteLine($"Polozhitelnite chisla sa: {positivecount}");
            }

            //output
            Console.WriteLine(string.Join(" , ",numbers));
            


        }
    }
}
