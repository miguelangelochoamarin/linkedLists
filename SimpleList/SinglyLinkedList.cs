using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleList;
public class SinglyLinkedList<T>
{
        private Node<T>? _head;
        public SinglyLinkedList()
        {
            _head = null;
        }
    public void InsertAtBeginning(T data)
    {
        var newNode = new Node<T>(data);
        newNode.Next = _head;
        _head = newNode;
    }
}
