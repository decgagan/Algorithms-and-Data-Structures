using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace objects_Library
{
    class Person : IComparable
    {
        private int age;
        private string name;

        public Person(string name)
        {
            Name = name;
            age = 18;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public int CompareTo(object obj)
        {
            Person other = (Person)obj;
            return Name.CompareTo(other.Name);
        }
    }
}
