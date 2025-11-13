using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class TreeNode
    {
        public TreeNode(int? val = null, TreeNode? left = null, TreeNode? right = null) {
            Value = val;
            Left = left;
            Right = right;
        }
        public int? Value { get; set; }
        public TreeNode? Left { get; set; }
        public TreeNode? Right { get; set; }
    }
}
