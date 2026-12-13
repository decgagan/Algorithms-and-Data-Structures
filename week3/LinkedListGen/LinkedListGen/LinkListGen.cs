using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedListGen
{
    public class LinkListGen<T> where T : IComparable
    {
        private NodeGen<T> head;

        public LinkListGen()
        {
            head = null;
        }

        public void AddToHead(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);
            newNode.Next = head;
            head = newNode;
        }

        public string DisplayItems()
        {
            NodeGen<T> temp = head;
            string buffer = "";
            while (temp != null)
            {
                if (buffer.Length > 0)
                {
                    buffer += " -> ";
                }
                buffer += temp.Data;
                temp = temp.Next;
            }
            return buffer;
        }

        public int NumberOfItems()
        {
            NodeGen<T> temp = head;
            int count = 0;
            while (temp != null)
            {
                count++;
                temp = temp.Next;
            }
            return count;
        }

        public bool IsPresentItem(T item)
        {
            NodeGen<T> temp = head;
            while (temp != null)
            {
                if (item.CompareTo(temp.Data) == 0)
                {
                    return true;
                }
                temp = temp.Next;
            }
            return false;
        }
        public void AppendItem(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);
            if (head == null)
            {
                head = newNode;
                return;
            }

            NodeGen<T> temp = head;
            while (temp.Next != null)
            {
                temp = temp.Next;
            }
            temp.Next = newNode;
        }
        public bool RemoveItem(T item)
        {
            NodeGen<T> current = head;
            NodeGen<T> previous = null;

            while (current != null)
            {
                if (item.CompareTo(current.Data) == 0)
                {
                    if (previous == null)
                    {
                        head = current.Next;
                    }
                    else
                    {
                        previous.Next = current.Next;
                    }
                    return true;
                }

                previous = current;
                current = current.Next;
            }

            return false;
        }
        public void InsertInOrder(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);
            NodeGen<T> current = head;
            NodeGen<T> previous = null;

            while (current != null && current.Data.CompareTo(item) < 0)
            {
                previous = current;
                current = current.Next;
            }

            newNode.Next = current;
            if (previous == null)
            {
                head = newNode;
            }
            else
            {
                previous.Next = newNode;
            }
        }
    }
}
