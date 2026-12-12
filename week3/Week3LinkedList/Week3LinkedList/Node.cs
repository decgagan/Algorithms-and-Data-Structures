using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3LinkedList
{
    public class Node
    {
        private int data;
        private Node next;

        public Node(int item)
        {
            Data = item;
            Next = null;
        }

        public int Data
        {
            get { return data; }
            set { data = value; }
        }

        public Node Next
        {
            get { return next; }
            set { next = value; }
        }
    }
}