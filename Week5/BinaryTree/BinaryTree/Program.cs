using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinaryTree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node<int> rootNode = new Node<int>(10);
            rootNode.Left = new Node<int>(6);
            rootNode.Right = new Node<int>(15);
            rootNode.Left.Left = new Node<int>(3);
            rootNode.Left.Right = new Node<int>(8);

            BinTree<int> tree = new BinTree<int>(rootNode);

            Console.WriteLine(tree.InOrder());


            BSTree<string> words = new BSTree<string>();
            words.InsertItem("pear");
            words.InsertItem("apple");
            words.InsertItem("orange");
            words.InsertItem("banana");
            words.InsertItem("mango");
            words.InsertItem("grape");
            words.InsertItem("kiwi");
            
            
            Console.WriteLine("InOrder words: " + words.InOrder());
            // Main tree: 10 at root, 5 on left (with children 3 and 7), 15 on right
            BSTree<int> t1 = new BSTree<int>();
            t1.InsertItem(10);
            t1.InsertItem(5);
            t1.InsertItem(15);
            t1.InsertItem(3);
            t1.InsertItem(7);

            // Exact same insertion order -> identical structure & values
            BSTree<int> t2 = new BSTree<int>();
            t2.InsertItem(10);
            t2.InsertItem(5);
            t2.InsertItem(15);
            t2.InsertItem(3);
            t2.InsertItem(7);

            // Same values, different insertion order -> different structure
            BSTree<int> t3 = new BSTree<int>();
            t3.InsertItem(3);
            t3.InsertItem(5);
            t3.InsertItem(7);
            t3.InsertItem(10);
            t3.InsertItem(15);

            // Valid subtree: matches the entire left branch of t1 (5 with children 3 and 7)
            BSTree<int> subValid = new BSTree<int>();
            subValid.InsertItem(5);
            subValid.InsertItem(3);
            subValid.InsertItem(7);

            // Invalid subtree: missing 7, so it doesn't include all descendants of 5
            BSTree<int> subPartial = new BSTree<int>();
            subPartial.InsertItem(5);
            subPartial.InsertItem(3);

            // Empty tree
            BSTree<int> empty = new BSTree<int>();

            Console.WriteLine("t1.Equals(t2) [Expect True]: " + t1.Equals(t2));
            Console.WriteLine("t1.Equals(t3) [Expect False]: " + t1.Equals(t3));
            Console.WriteLine("t1.SubTree(subValid) [Expect True]: " + t1.SubTree(subValid));
            Console.WriteLine("t1.SubTree(subPartial) [Expect False]: " + t1.SubTree(subPartial));
            Console.WriteLine("t1.SubTree(empty) [Expect True]: " + t1.SubTree(empty));

            Console.ReadKey();
        }
    }
}
