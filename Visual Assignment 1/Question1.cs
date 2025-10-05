using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Visual_Assignment_1
{
    
    
        // Question 1: Even or Odd Checker
        public class Question1
        {
            public static void Run()
            {
                Console.WriteLine("\n--- Question 1: Even or Odd Checker ---");
                Console.Write("Enter a number: ");
                int number = int.Parse(Console.ReadLine());

                if (number % 2 == 0)
                    Console.WriteLine($"{number} is Even.");
                else
                    Console.WriteLine($"{number} is Odd.");
            }
        }
    }



