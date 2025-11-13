using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Node
    {
        public Node(int val)
        {
            Value = val;
        }
        public int Value { get; set; }
        public Node? Next { get; set; }
    }

    public class NodeList
    {
        public NodeList(int val)
        {
            Value = val;
            neighbor = new List<NodeList>();
        }
        public int Value { get; set; }
        public List<NodeList>? neighbor { get; set; }
    }
    public class NodeRadom
    {
        public NodeRadom(int val, NodeRadom? next = null)
        {
            Value = val;
            Next = next;
        }
        public int Value { get; set; }
        public NodeRadom? Next { get; set; }
        public NodeRadom? Random { get; set; }
    }

    public class NodeChar
    {
        public NodeChar(char? val)
        {
            Value = val;
            Next = new Dictionary<char, NodeChar>();
        }
        public char? Value { get; set; }
        public Dictionary<char, NodeChar> ? Next { get; set; }
        public bool isEnd { get; set; }
    }
}