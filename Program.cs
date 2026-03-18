
using System.ComponentModel.Design;

namespace Prime_number
{
    class PrimeNumber
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number : ");
            int a;
            bool b = int.TryParse(Console.ReadLine(), out a);
            int count = 0;

            for (int i = 1; i <= a; i++)
            {
                if (a % i == 0)
                {
                    count = count + 1;
                }
            }
            if (count == 2)
            {
                Console.WriteLine($"The given number {a} is PrimeNumber");
            }
            else
            {
                Console.WriteLine("The given number is not PrimeNumber");
            }



        }
    }
}
