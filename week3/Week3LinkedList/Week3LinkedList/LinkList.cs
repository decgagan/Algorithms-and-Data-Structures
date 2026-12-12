using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3LinkedList
{
    public class LinkList
    {
        private Node head = null;

        public void AddToHead(int item)
        {
            Node newNode = new Node(item);
            // TODO: connect newNode to the old first node 
            newNode.Next = head;
            // TODO: make head refer to newNode 
            head = newNode;
        }

        public string DisplayItems()
        {
            Node temp = head;
            string buffer = "";

            while (temp != null)
            {
                // TODO: append temp.Data to buffer 
                buffer += temp.Data + " ";
                // TODO: move temp to the next node 
                temp = temp.Next;
            }
            return buffer;
        }

        public int NumberOfItems()
        {
            Node temp = head;
            int count = 0;

            while (temp != null)
            {
                // TODO: update count and move temp 
                count++;
                temp = temp.Next;   
            }
            return count;
        }

        public bool IsPresent(int item)
        {
            Node temp = head;

            while (temp != null)
            {
                // TODO: return true when temp.Data matches item 
                if (temp.Data == item)
                {
                    return true;
                }
                // TODO: otherwise move to the next node 
                temp = temp.Next;
            }
            return false;
        }
    }
    }
