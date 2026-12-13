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
            Console.ReadKey();
        }
    }
}
