using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week1AdvancedQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== D3: Unique Array Values ===");
            int[] uniqueArr = new int[100];
            for (int i = 0; i < 100; i++)
            {
                uniqueArr[i] = i * 3; // 0, 3, 6, ..., 297 (all unique, <= 300)
            }

            int[] duplicateArr = new int[100];
            for (int i = 0; i < 100; i++)
            {
                duplicateArr[i] = i;
            }
            duplicateArr[99] = 42; // Introduce a duplicate

            Console.WriteLine("Unique array (100 items):    " + HasUniqueValues(uniqueArr));    // True
            Console.WriteLine("Duplicate array (100 items): " + HasUniqueValues(duplicateArr)); // False
            Console.WriteLine();

            // --- D4: String permutation (case-sensitive, spaces counted) ---
            Console.WriteLine("=== D4: String Permutation ===");
            Console.WriteLine("'listen' & 'silent':   " + IsPermutation("listen", "silent"));     // True
            Console.WriteLine("'Dog' & 'god':         " + IsPermutation("Dog", "god"));           // False (case-sensitive)
            Console.WriteLine("'a b c' & 'c b a':     " + IsPermutation("a b c", "c b a"));       // True
            Console.WriteLine("'a b c' & 'abc':       " + IsPermutation("a b c", "abc"));         // False (spaces differ)
            Console.WriteLine();

            // --- D5: Unique characters in a string ---
            Console.WriteLine("=== D5: Unique Characters ===");
            Console.WriteLine("Empty string (\"\"):     " + HasUniqueChars(""));      // True
            Console.WriteLine("One char (\"a\"):        " + HasUniqueChars("a"));     // True
            Console.WriteLine("Repeated (\"hello\"):   " + HasUniqueChars("hello")); // False
            Console.WriteLine("Mixed case (\"Aa\"):     " + HasUniqueChars("Aa"));    // True
            Console.WriteLine("Single space (\"a b\"):  " + HasUniqueChars("a b"));   // True
            Console.WriteLine("Two spaces (\"a b \"):   " + HasUniqueChars("a b "));  // False

            Console.ReadKey();
        }
        static bool HasUniqueValues(int[] numbers)
        {
            bool[] seen = new bool[301];
            foreach (int num in numbers)
            {
                if (seen[num])
                    return false;
                seen[num] = true;
            }
            return true;
        }
        static bool IsPermutation(string s1, string s2)
        {
            if (s1.Length != s2.Length)
                return false;

            char[] a = s1.ToCharArray();
            char[] b = s2.ToCharArray();
            Array.Sort(a);
            Array.Sort(b);

            return new string(a) == new string(b);
        }
        static bool HasUniqueChars(string input)
        {
            var seen = new System.Collections.Generic.HashSet<char>();
            foreach (char c in input)
            {
                if (!seen.Add(c))
                    return false;
            }
            return true;
        }
    }
}
