using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week4Recursion
{
    internal class Program
    {
        static void Range(int start, int stop)
        {
            if(start >= stop)
            {
                Console.WriteLine(stop);
                return;

            }
            Console.WriteLine(start);
            Range(start + 1, stop);
        }


        static void Main(string[] args)
        {
            Range(1, 10);
            Console.WriteLine(GetNumberString(4));
            Console.WriteLine(Multiply(3, 4));
            Console.WriteLine(Multiply(8, 1));
            Console.WriteLine(Power(2, 3));
        }
        static string GetNumberString(int n)
        {
            if (n == 0)
            {
                return "0";
            }
            return n + ", " + GetNumberString(n - 1);
        }
        static int Multiply(int x, int y)
        {
            if (y == 1)
            {
                return x;
            }
            return x + Multiply(x, y - 1);
        }
        static int Power(int x, int y)
        {
            if (y == 0)
            {
                return 1;
            }
            return x * Power(x, y - 1);

        }
    }
}
