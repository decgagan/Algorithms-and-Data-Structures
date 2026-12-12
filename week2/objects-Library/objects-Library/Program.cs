using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace objects_Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p1 = new Person("Alice");
            Person p2 = new Person("Bob");
            p2.Age = 34;

            Console.WriteLine($"{p1.Name}, Age: {p1.Age}");
            Console.WriteLine($"{p2.Name}, Age: {p2.Age}");
            Console.WriteLine("p1.CompareTo(p2): " + p1.CompareTo(p2));
            Console.WriteLine();

            Book[] books = new Book[3];
            books[0] = new Book(new Person("Herman Melville"), "Moby Dick");
            books[1] = new Horror("The Shining");
            books[2] = new Book(new Person("James Joyce"), "Ulysses");

            foreach (Book book in books)
            {
                Console.WriteLine("{0}  {1}", book.Author.Name, book.Title);
                book.GetSummary();
            }

            Console.ReadKey();
        }
    }
}
