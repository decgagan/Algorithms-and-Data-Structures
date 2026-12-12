using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dataAlgoWeek1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("what is your name?");
            string name = Console.ReadLine();
            Console.WriteLine("Hello " + name + "!");

            string input; 
            int num1, num2;

            Console.WriteLine("Enter first number: ");
            input = Console.ReadLine();
            num1 = Convert.ToInt32(input);

            Console.WriteLine("Enter second number: ");
            input = Console.ReadLine();
            num2 = Convert.ToInt32(input);
            Console.WriteLine("Sum is: {0}", Add(num1, num2));
            Console.WriteLine("Product is: {0}", Multiply(num1, num2));
            Console.WriteLine("Power (num1 ^ num2) is: {0}", Power(num1, num2));
            Console.ReadKey();
        }

        static int Add(int a, int b)
        {
            return a + b;
        }

        static int Multiply(int a, int b)
        {
            return a * b;
        }

        static int Power(int a, int b)
        {
           int result = 1;
           for (int i = 0; i < b; i++)
           {
               result *= a;
           }
           return result;
        }
    }
}
