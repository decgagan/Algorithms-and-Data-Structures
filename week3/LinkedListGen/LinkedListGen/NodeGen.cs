using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedListGen
{
    public class NodeGen<T> where T : IComparable
    {
        private T data;
        private NodeGen<T> next;

        public NodeGen(T item)
        {
            Data = item;
            Next = null;
        }

        public T Data
        {
            get { return data; }
            set { data = value; }
        }

        public NodeGen<T> Next
        {
            get { return next; }
            set { next = value; }
        }

        public int CompareTo(object obj)
        {
            T other = (T)obj;
            return Data.CompareTo(other);
        }
    }
}
