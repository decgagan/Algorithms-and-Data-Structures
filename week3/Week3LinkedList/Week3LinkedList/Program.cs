using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3LinkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node first = new Node(5);
            Console.WriteLine(first.Data);          // expected: 5 
            Console.WriteLine(first.Next == null);  // expected: True 
            
            LinkList testList = new LinkList();
            testList.AddToHead(2);
            testList.AddToHead(8);
            testList.AddToHead(5);

            Console.WriteLine(testList.DisplayItems());
            Console.WriteLine(testList.NumberOfItems());
            Console.WriteLine(testList.IsPresent(8));
            Console.WriteLine(testList.IsPresent(10));

        }

    }
}
