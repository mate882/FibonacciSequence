using System;

namespace MyFirstProgram
{
    class Program
    {
        static void Main(string[] args)
        {      
            int start = 0;
            int next = 1;
            int number;

            Console.WriteLine("Write N number: ");
            number = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < number; i++)
            {   
                Console.WriteLine(start);
                (start, next) = (next, start + next);
            }

            Console.ReadKey();
        }
    }
}