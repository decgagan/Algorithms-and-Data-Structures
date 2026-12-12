using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace objects_Library
{
    class Book : IComparable
    {
        private string title;
        private Person author;

        public Book(string title)
        {
            this.title = title;
        }

        public Book(Person author, string title)
        {
            this.author = author;
            this.title = title;
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public Person Author
        {
            get { return author; }
            set { author = value; }
        }

        public int CompareTo(object obj)
        {
            Book other = (Book)obj;
            return Title.CompareTo(other.Title);
        }

        public void GetSummary()
        {
            string authorName = Author != null ? Author.Name : "Unknown";
            string authorAge = Author != null ? Author.Age.ToString() : "N/A";
            Console.WriteLine($"Title: {Title} | Author: {authorName} | Author Age: {authorAge}");
        }
    }
}
