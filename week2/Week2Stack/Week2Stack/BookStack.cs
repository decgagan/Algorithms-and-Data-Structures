using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2Stack
{
    class BookStack
    {
        private string[] items;
        private int top;

        public BookStack(int capacity = 10)
        {
            items = new string[capacity];
            top = -1;
        }

        public bool IsEmpty => top == -1;

        public void Push(string item)
        {
            if (top >= items.Length - 1)
            {
                throw new InvalidOperationException("Stack is full.");
            }

            items[++top] = item;
        }

        public string Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            return items[top--];
        }

        public string Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            return items[top];
        }
    }
}
