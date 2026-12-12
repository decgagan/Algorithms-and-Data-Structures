using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2Palindromes
{
    class CharStack
    {
        private char[] items;
        private int top;

        public CharStack(int capacity)
        {
            items = new char[capacity];
            top = 0;
        }

        public bool IsEmpty => top == 0;

        public void Push(char c)
        {
            if (top >= items.Length)
            {
                throw new InvalidOperationException("Stack is full.");
            }
            items[top++] = c;
        }

        public char Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Stack is empty.");
            }
            return items[--top];
        }
    }

    internal class Program
    {
        static bool IsPalindrome(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return true;
            }

            CharStack stack = new CharStack(input.Length);
            foreach (char c in input)
            {
                stack.Push(c);
            }

            foreach (char c in input)
            {
                if (c != stack.Pop())
                {
                    return false;
                }
            }

            return true;
        }

        static void Main(string[] args)
        {
            string[] tests = { "racecar", "madam", "hello", "abba", "a" };

            foreach (string word in tests)
            {
                Console.WriteLine($"{word,-8} -> {IsPalindrome(word)}");
            }

            Console.ReadKey();
        }
    }
}
