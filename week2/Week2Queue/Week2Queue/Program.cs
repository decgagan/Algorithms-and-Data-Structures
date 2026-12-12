using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2Queue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IntQueue queue = new IntQueue(4);

            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);
            queue.Enqueue(40);

            Console.WriteLine("After 4 enqueues: " + queue.GetContents()); // [10, 20, 30, 40]
            Console.WriteLine("Count: " + queue.Count());                  // 4
            Console.WriteLine("IsFull: " + queue.IsFull());                // True

            Console.WriteLine("Dequeued: " + queue.Dequeue());             // 10
            Console.WriteLine("Dequeued: " + queue.Dequeue());             // 20
            Console.WriteLine("Peek front: " + queue.Peek());              // 30

            // These two wrap circularly into indices 0 and 1
            queue.Enqueue(50);
            queue.Enqueue(60);

            Console.WriteLine("After wrap-around: " + queue.GetContents()); // [30, 40, 50, 60]
            Console.WriteLine("Count: " + queue.Count());                   // 4

            while (!queue.IsEmpty())
            {
                Console.WriteLine("Draining: " + queue.Dequeue());
            }

            Console.WriteLine("After draining: " + queue.GetContents());    // []
            Console.ReadKey();
        }
    }
}
