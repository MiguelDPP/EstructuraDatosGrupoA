using System;
using System.Collections.Generic;
using System.Text;

namespace EstructuraDeDatos.DynamicStructure
{
    public class NodeArbol
    {
        public int Data { get; set; }
        public NodeArbol? Left { get; set; }
        public NodeArbol? Right { get; set; }
        public NodeArbol(int data)
        {
            Data = data;
        }
    }
    public class ArbolBinarioBusqueda
    {
        private NodeArbol? Root { get; set; }
        public int Count { get; private set; }
        public bool IsEmpty => Root == null;
        public ArbolBinarioBusqueda()
        {
            Count = 0;
        }

        public void Insert(int data)
        {
            Root = InsertRecursive(Root, data);
        }
        private NodeArbol? InsertRecursive(NodeArbol? current, int data)
        {
            if (current == null)
            {
                NodeArbol n = new NodeArbol(data);
                return n;
            }

            if (data <= current.Data)
            {
                current.Left = InsertRecursive(current.Left, data);
            }
            else
            {
                current.Right = InsertRecursive(current.Right, data);
            }

            return current;
        }

        public string PreOrder()
        {
            string result = "[";
            PreOrderRecursive(Root, ref result);


            return $"{result}]";
        }

        private void PreOrderRecursive(NodeArbol? current, ref string result)
        {
            if (current == null) return;

            result += $", {current.Data}";
            PreOrderRecursive(current.Left, ref result);
            PreOrderRecursive(current.Right, ref result);
        }

        public void InOrder()
        {
            InOrderRecursive(Root);
        }

        private void InOrderRecursive(NodeArbol? current)
        {
            if (current == null) return;

            InOrderRecursive(current.Left);
            Console.WriteLine(current.Data);
            InOrderRecursive(current.Right);
        }
        public void PostOrder()
        {
            PostOrderRecursive(Root);
        }

        private void PostOrderRecursive(NodeArbol? current)
        {
            if (current == null) return;

            PostOrderRecursive(current.Left);
            PostOrderRecursive(current.Right);
            Console.WriteLine(current.Data);
        }
    }
}
