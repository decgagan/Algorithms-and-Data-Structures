using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedListGen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkListGen<int> intList = new LinkListGen<int>();
            intList.AddToHead(2);
            intList.AddToHead(8);
            intList.AddToHead(5);
            Console.WriteLine("Int list: " + intList.DisplayItems());       // 5 -> 8 -> 2
            Console.WriteLine("Count: " + intList.NumberOfItems());         // 3
            Console.WriteLine("Has 8? " + intList.IsPresentItem(8));        // True

            LinkListGen<string> stringList = new LinkListGen<string>();
            stringList.AddToHead("Charlie");
            stringList.AddToHead("Bob");
            stringList.AddToHead("Alice");
            Console.WriteLine("String list: " + stringList.DisplayItems()); // Alice -> Bob -> Charlie
            Console.WriteLine("Count: " + stringList.NumberOfItems());      // 3
            Console.WriteLine("Has Bob? " + stringList.IsPresentItem("Bob")); // True


            LinkListGen<int> orderedList = new LinkListGen<int>();
            orderedList.InsertInOrder(8);  // front (empty list) -> 8
            orderedList.InsertInOrder(4);  // front -> 4 -> 8
            orderedList.InsertInOrder(10); // end   -> 4 -> 8 -> 10
            orderedList.InsertInOrder(6);  // middle -> 4 -> 6 -> 8 -> 10
            orderedList.AppendItem(12);    // end   -> 4 -> 6 -> 8 -> 10 -> 12

            Console.WriteLine("After inserts & append: " + orderedList.DisplayItems());

            orderedList.RemoveItem(4);  // remove head
            orderedList.RemoveItem(8);  // remove middle
            orderedList.RemoveItem(12); // remove tail

            Console.WriteLine("After removals: " + orderedList.DisplayItems()); // 6 -> 10
            Console.ReadKey();


        }
    }
}
