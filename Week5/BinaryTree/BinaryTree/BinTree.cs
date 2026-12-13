using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinaryTree
{
    class BinTree<T> where T : IComparable
    {
        protected Node<T> root;

        public BinTree() // creates an empty tree 
        {
            root = null;
        }

        public BinTree(Node<T> node) //creates a tree with node as the root 
        {
            root = node;
        }
        private void InOrder(Node<T> tree, ref string buffer)
        {
            if (tree != null)
            {
                InOrder(tree.Left, ref buffer);
                buffer += tree.Data + " ";
                InOrder(tree.Right, ref buffer);
            }
        }
        public string InOrder()
        {
            string buffer = "";
            InOrder(root, ref buffer);
            return buffer;
        }
    }
}
