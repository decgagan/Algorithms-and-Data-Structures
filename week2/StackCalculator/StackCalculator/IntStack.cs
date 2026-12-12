using System;
using System.Collections.Generic;
using System.Text;

namespace StackCalculator
{
    class IntStack
    {
        private const int maxsize = 50;
        private int top = 0;
        private int[] array = new int[maxsize];

        public void Push(int value)
        {
            if (IsFull())
                throw new InvalidOperationException("Stack is full");
            array[top++] = value;
        }

        public int Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty");
            return array[--top];
        }

        public int Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty");
            return array[top - 1];
        }

        // C8: Exchange (swap) the top two elements of the stack
        public void Exchange()
        {
            if (top < 2)
                throw new InvalidOperationException("Need at least two items on the stack to exchange");

            int temp = array[top - 1];
            array[top - 1] = array[top - 2];
            array[top - 2] = temp;
        }

        public bool IsEmpty() { return top == 0; }
        public bool IsFull() { return top == maxsize; }
        public int Count() { return top; }

        public int[] ToArrayTopToBottom()
        {
            int[] result = new int[top];
            for (int i = 0; i < top; i++)
            {
                result[i] = array[top - 1 - i];
            }
            return result;
        }
        public string Print()
        {
            if (IsEmpty())
            {
                return string.Empty;
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = top - 1; i >= 0; i--)
            {
                sb.AppendLine(array[i].ToString());
            }
            return sb.ToString().TrimEnd();
        }
    }

}
