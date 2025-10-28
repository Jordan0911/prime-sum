namespace prime_sum
{
    internal class Program
    {
        static int Primedsum (int n)
        {
            int sum = 0;    
            for (int i = 2; i <= n; i++)
            {
                if (n % i == 0)
                {
                    if (ItsPrime(i) == true)
                    {
                        sum += i;
                    }
                }
            }   
            return sum; 
        }


        static bool ItsPrime(int number)
        {
            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                { 
                    return false;
                }
            }
            return true;    
        }




        static void Main(string[] args)
        {
         int number=  Convert.ToInt32 (Console.ReadLine());
            Console.WriteLine( Primedsum(number));
            Console.WriteLine(ItsPrime(number));
        }
    }

}