// See https://aka.ms/new-console-template for more information

using System;

namespace BinaryTree
{
    public class Node<T> where T : IComparable<T>
    {
        public T Data { get; set; }
        public Node<T> Left { get; set; }
        public Node<T> Right { get; set; }

        public Node(T data)
        {
            Data = data;
        }
    }

    public class BinaryTree<T> where T : IComparable<T>
    {
        public Node<T> Root { get; private set; }

        public void Insert(T value)
        {
            Root = InsertRecursive(Root, value);
        }

        private Node<T> InsertRecursive(Node<T> node, T value)
        {
            if (node == null)
                return new Node<T>(value);

            if (value.CompareTo(node.Data) < 0)
                node.Left = InsertRecursive(node.Left, value);
            else if (value.CompareTo(node.Data) > 0)
                node.Right = InsertRecursive(node.Right, value);

            return node;
        }

        public bool Search(T value)
        {
            return SearchRecursive(Root, value) != null;
        }

        private Node<T> SearchRecursive(Node<T> node, T value)
        {
            if (node == null)
                return null;

            int cmp = value.CompareTo(node.Data);
            if (cmp == 0)
                return node;
            else if (cmp < 0)
                return SearchRecursive(node.Left, value);
            else
                return SearchRecursive(node.Right, value);
        }

        public void PrintInOrder()
        {
            InOrderTraversal(Root);
            Console.WriteLine();
        }

        private void InOrderTraversal(Node<T> node)
        {
            if (node == null) return;

            InOrderTraversal(node.Left);
            Console.Write($"{node.Data} ");
            InOrderTraversal(node.Right);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BinaryTree<int> bst = new BinaryTree<int>();

            bst.Insert(5);
            bst.Insert(3);
            bst.Insert(7);
            bst.Insert(1);
            bst.Insert(4);
            bst.Insert(6);
            bst.Insert(8);

            Console.WriteLine("Prvky ve stromu (in-order):");
            bst.PrintInOrder();

            Console.WriteLine();

            Console.Write("Zadej číslo, které chceš vyhledat: ");
            int hledane = int.Parse(Console.ReadLine());

            if (bst.Search(hledane))
                Console.WriteLine($"Prvek {hledane} ve stromu JE.");
            else
                Console.WriteLine($"Prvek {hledane} ve stromu NENÍ.");

            Console.WriteLine("\nProgram skončil. Stiskni libovolnou klávesu...");
            Console.ReadKey();
        }
    }
}
