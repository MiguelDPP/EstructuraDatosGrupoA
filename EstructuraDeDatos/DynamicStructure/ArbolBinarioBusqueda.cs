using EstructuraDeDatos.Domain;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EstructuraDeDatos.DynamicStructure
{
    public class NodeArbol<T>
    {
        public T Data { get; set; }
        public NodeArbol<T>? Left { get; set; }
        public NodeArbol<T>? Right { get; set; }
        public NodeArbol(T data)
        {
            Data = data;
        }
    }

    public class Prueba
    {
        private ArbolBinarioBusqueda<Estudiante> _busquedaEstudiantes;

        public Prueba()
        {
            // InitComponents();

            _busquedaEstudiantes = new ArbolBinarioBusqueda<Estudiante>(
                 (Estudiante estudiante1, Estudiante estudiante2) =>
                 {
                     // Un comentario

                     // E1: 123456
                     // E2: 123455
                     return estudiante1.Id.CompareTo(estudiante2.Id);
                 }    
            );
        }
    }

    public class ArbolBinarioBusqueda<T>: IEnumerable<T>
    {
        private NodeArbol<T>? Root { get; set; }
        public int Count { get; private set; }
        public bool IsEmpty => Root == null;
        // Delegate Comparasion
        private Comparison<T> _comparison;
        public ArbolBinarioBusqueda(Comparison<T> comparison)
        {
            Count = 0;
            _comparison = comparison;
        }

        public bool Search(T data)
        {
            return SearchRecursive(Root, data);
        }

        private bool SearchRecursive(NodeArbol<T>? current, T data)
        {
            if (current == null) return false;

            if (_comparison(current.Data, data) == 0) return true;

            if (_comparison(data, current.Data) < 0)
            {
                return SearchRecursive(current.Left, data);
            }

            return SearchRecursive(current.Right, data);
        }

        public void Insert(T data)
        {
            Root = InsertRecursive(Root, data);
        }
        private NodeArbol<T>? InsertRecursive(NodeArbol<T>? current, T data)
        {
            if (current == null)
            {
                NodeArbol<T> n = new NodeArbol<T>(data);
                return n;
            }

            //if (data <= current.Data)
            //              E1          E2
            if (_comparison(data, current.Data) <= 0)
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

        private void PreOrderRecursive(NodeArbol<T>? current, ref string result)
        {
            if (current == null) return;

            result += $", {current.Data}";
            PreOrderRecursive(current.Left, ref result);
            PreOrderRecursive(current.Right, ref result);
        }

        public void InOrder()
        {
            Lista<T> elements = new Lista<T>();
            InOrderRecursive(Root, elements);
        }

        private void InOrderRecursive(NodeArbol<T>? current, Lista<T> elements)
        {
            if (current == null) return;

            InOrderRecursive(current.Left, elements);
            //Console.WriteLine(current.Data);
            elements.Add(current.Data);
            InOrderRecursive(current.Right, elements);
        }
        public void PostOrder()
        {
            PostOrderRecursive(Root);
        }

        private void PostOrderRecursive(NodeArbol<T>? current)
        {
            if (current == null) return;

            PostOrderRecursive(current.Left);
            PostOrderRecursive(current.Right);
            Console.WriteLine(current.Data);
        }

        public Lista<T> PorNivel()
        {
            Lista<T> data = new Lista<T>();
            if (!IsEmpty)
            {
                Cola<NodeArbol<T>> elements = new Cola<NodeArbol<T>>();
                NodeArbol<T>? current = null;
                elements.EnQueue(Root!);

                while(!elements.IsEmpty)
                {
                    current = elements.DeQueue();
                    if (current.Left != null)
                    {
                        elements.EnQueue(current.Left);
                    }

                    if (current.Right != null)
                    {
                        elements.EnQueue(current.Right);
                    }

                    data.Add(current.Data);
                } 
            }

            return data;
        }

        // InOrden
        public IEnumerator<T> GetEnumerator()
        {
            if (!IsEmpty)
            {
                Pila<NodeArbol<T>> elements = new Pila<NodeArbol<T>>();
                NodeArbol<T>? current = Root;

                while(current != null || !elements.IsEmpty)
                {
                    while(current != null)
                    {
                        elements.Push(current);
                        current = current.Left;
                    }

                    current = elements.Pop();
                    //Estudiar el yield
                    yield return current.Data;

                    current = current.Right;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
