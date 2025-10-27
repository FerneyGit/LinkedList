using System;
using System.Collections.Generic;

namespace LinkedList.Core;

public class SinglyLinkedList<T> where T : IComparable<T>
{
    private SimpleNode<T>? _head;
    private SimpleNode<T>? _tail;

    public SinglyLinkedList()
    {
        _head = null;
        _tail = null;
    }

    /// <summary>
    /// Add inserts maintaining ascending order, allows duplicates
    /// </summary>
    /// <returns></returns>
    public void InsertOrdered(T data)
    {
        var newNode = new SimpleNode<T>(data);

        /// /// <summary>
        /// Empty list
        /// </summary>
        /// <returns></returns>
        if (_head == null)
        {
            _head = _tail = newNode;
            return;
        }

        /// <summary>
        /// Insert before head if less than or equal
        /// </summary>
        /// <returns></returns>
        if (data.CompareTo(_head.Data!) <= 0)
        {
            newNode.Next = _head;
            _head!.Prev = newNode;
            _head = newNode;
            return;
        }

        /// <summary>
        /// Insert at end if greater than or equal to tail
        /// </summary>
        /// <returns></returns>
        if (data.CompareTo(_tail!.Data!) >= 0)
        {
            _tail.Next = newNode;
            newNode.Prev = _tail;
            _tail = newNode;
            return;
        }

        /// <summary>
        /// Find intermediate position
        /// </summary>
        /// <returns></returns>
        var current = _head;
        while (current != null && data.CompareTo(current.Data!) > 0)
        {
            current = current.Next;
        }

        /// <summary>
        /// insert before current
        /// </summary>
        /// <returns></returns>
        if (current != null)
        {
            var prev = current.Prev;
            prev!.Next = newNode;
            newNode.Prev = prev;
            newNode.Next = current;
            current.Prev = newNode;
        }
    }

    /// <summary>
    /// Show forward
    /// </summary>
    /// <returns></returns>
    public void PrintForward()
    {
        var current = _head;
        while (current != null)
        {
            Console.Write($"{current.Data}");
            if (current.Next != null) Console.Write(" -> ");
            current = current.Next;
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Show backward
    /// </summary>
    /// <returns></returns>
    public void PrintBackward()
    {
        var current = _tail;
        while (current != null)
        {
            Console.Write($"{current.Data}");
            if (current.Prev != null) Console.Write(" -> ");
            current = current.Prev;
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Sort decently, reverse current order (ascending <-> descending)
    /// </summary>
    /// <returns></returns>
    public void ReverseOrder()
    {
        /// <summary>
        /// swap head and tail and traverse by swapping prev/next
        /// </summary>
        /// <returns></returns>
        var current = _head;
        SimpleNode<T>? tmp = null;
        while (current != null)
        {
            tmp = current.Prev;
            current.Prev = current.Next;
            current.Next = tmp;
            current = current.Prev;
        }

        /// <summary>
        /// Adjust head and tail
        /// </summary>
        /// <returns></returns>
        if (tmp != null)
        {
            _tail = _head;
            _head = tmp.Prev;
        }
    }

    /// <summary>
    /// Exists if at least one element exists in the list
    /// </summary>
    /// <returns></returns>
    public bool Exists(T value)
    {
        var current = _head;
        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Data!, value)) return true;
            current = current.Next;
        }
        return false;
    }

    /// <summary>
    /// Delete first occurrence
    /// </summary>
    /// <returns></returns>
    public bool RemoveFirstOccurrence(T value)
    {
        var current = _head;
        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Data!, value))
            {
                if (current.Prev == null)
                {
                    _head = current.Next;
                    if (_head != null) _head.Prev = null;
                    else _tail = null;
                }
                else if (current.Next == null) 
                {
                    _tail = current.Prev;
                    _tail!.Next = null;
                }
                else 
                {
                    current.Prev.Next = current.Next;
                    current.Next.Prev = current.Prev;
                }
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    /// <summary>
    /// Delete all occurrences
    /// </summary>
    /// <returns></returns>
    public int RemoveAllOccurrences(T value)
    {
        int removed = 0;
        var current = _head;
        while (current != null)
        {
            var next = current.Next;
            if (EqualityComparer<T>.Default.Equals(current.Data!, value))
            {
                if (current.Prev == null)
                {
                    _head = current.Next;
                    if (_head != null) _head.Prev = null;
                    else _tail = null;
                }
                else if (current.Next == null)
                {
                    _tail = current.Prev;
                    _tail!.Next = null;
                }
                else
                {
                    current.Prev.Next = current.Next;
                    current.Next.Prev = current.Prev;
                }
                removed++;
            }
            current = next;
        }
        return removed;
    }

    /// <summary>
    /// Show the mode(s)
    /// </summary>
    /// <returns></returns>
    public List<T> Modes()
    {
        var freq = new Dictionary<T, int>();
        var current = _head;
        while (current != null)
        {
            var key = current.Data!;
            if (freq.ContainsKey(key)) freq[key] = freq[key] + 1;
            else freq[key] = 1;
            current = current.Next;
        }

        var modes = new List<T>();
        if (freq.Count == 0) return modes;

        int max = 0;
        foreach (var kv in freq)
        {
            if (kv.Value > max) max = kv.Value;
        }

        foreach (var kv in freq)
        {
            if (kv.Value == max) modes.Add(kv.Key);
        }

        return modes;
    }

    /// <summary>
    /// Display occurrence chart (value + asterisks)
    /// </summary>
    public void PrintGraph()
    {
        var freq = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var current = _head;
        while (current != null)
        {
            var key = current.Data!.ToString() ?? string.Empty;
            if (freq.ContainsKey(key)) freq[key] = freq[key] + 1;
            else freq[key] = 1;
            current = current.Next;
        }

        foreach (var kv in freq)
        {
            Console.Write($"{kv.Key} ");
            for (int i = 0; i < kv.Value; i++) Console.Write("*");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Helper method to empty the list
    /// </summary>
    public void Clear()
    {
        _head = null;
        _tail = null;
    }

    /// <summary>
    /// Method to get all elements
    /// </summary>
    /// <returns></returns>
    public List<T> ToList()
    {
        var list = new List<T>();
        var current = _head;
        while (current != null)
        {
            list.Add(current.Data!);
            current = current.Next;
        }
        return list;
    }
}
