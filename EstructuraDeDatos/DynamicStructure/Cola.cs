using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EstructuraDeDatos.DynamicStructure
{
    public class NodeCola<T> where T : class
    {
        public T Data { get; set; }
        public NodeCola<T>? Next { get; set; }

        public NodeCola(T data)
        {
            Data = data;
        }
    }

    public class Cola<T> : IEnumerable<T> where T : class
    {
        private NodeCola<T>? Front { get; set; }
        private NodeCola<T>? Rail { get; set; }
        public int Count { get; private set; }
        public bool IsEmpty
        {
            get
            {
                return Front == null;
            }
        }

        public T? Peek()
        {
            return Front?.Data;
        }

        public void EnQueue(T data)
        {
            NodeCola<T> n = new NodeCola<T>(data);
            if (IsEmpty)
            {
                Front = n;
            } else
            {
                Rail!.Next = n;
            }
            Rail = n;
            Count++;
        }

        public T? DeQueue()
        {
            T? data = Front?.Data;
            if (Count == 1)
            {
                Rail = null;
            }
            Front = Front?.Next;
            Count--;
            return data;
        }

        public void Clear()
        {
            Front = Rail = null;
            Count = 0;
        }
        public bool Exists(Predicate<T> check)
        {
            NodeCola<T> temp = Front;
            while (temp != null)
            {
                if (check(temp.Data))
                {
                    return true;
                }

                temp = temp.Next;
            }

            return false;
        }

        public IEnumerator<T> GetEnumerator()
        {
            NodeCola<T>? temp = Front;
            while (temp != null)
            {
                yield return temp.Data;

                temp = temp.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
