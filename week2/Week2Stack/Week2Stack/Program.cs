using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2Stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BookStack stack = new BookStack();
            stack.Push("Moby Dick");
            stack.Push("The Shining");
            stack.Push("Ulysses");

            Console.WriteLine("Top (Peek): " + stack.Peek());
            Console.WriteLine("Removed (Pop): " + stack.Pop());
            Console.WriteLine("Top after Pop (Peek): " + stack.Peek());

            Console.ReadKey();
        }
    }
}
