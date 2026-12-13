using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinaryTree
{
    class BSTree<T> : BinTree<T> where T : IComparable
    { // //root declared as protected in Parent Class – Binary Tree 
        public BSTree()
        {
            root = null;
        }

        public void InsertItem(T item)
        {
            InsertItem(item, ref root);
        }

        private void InsertItem(T item, ref Node<T> tree)
        {
            if (tree == null)
            {
                tree = new Node<T>(item);
                return;
            }

            int comparison = item.CompareTo(tree.Data);
            if (comparison < 0)
            {
                InsertItem(item, ref tree.Left);
            }
            else if (comparison > 0)
            {
                InsertItem(item, ref tree.Right);
            }
        }
        public int Height(Node<T> root)
        {
            return height(root);
        }
        public int Count(Node<T> root)
        {
            return count(root);
        }
        public Boolean Contains(Node<T> root, T item)
        {
            return contains(root, item);
        }
        private int height(Node<T> tree)
        {
            if (tree == null)
            {
                return 0;
            }
            else
            {
                int leftHeight = height(tree.Left);
                int rightHeight = height(tree.Right);
                return Math.Max(leftHeight, rightHeight) + 1;
            }
        }
        private int count(Node<T> tree)
        {
            if (tree == null)
            {
                return 0;
            }
            else
            {
                return 1 + count(tree.Left) + count(tree.Right);
            }
        }
        private Boolean contains(Node<T> tree, T item)
        {
            if (tree == null)
            {
                return false;
            }
            int comparison = item.CompareTo(tree.Data);
            if (comparison == 0)
            {
                return true;
            }
            else if (comparison < 0)
            {
                return contains(tree.Left, item);
            }
            else
            {
                return contains(tree.Right, item);
            }
        }
    }
}

