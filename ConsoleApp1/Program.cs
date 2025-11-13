using ConsoleApp1;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
void PrintMatrix(int[,] matrix)
{
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            Console.Write(matrix[i, j] + " ");
        }
        Console.WriteLine();
    }
}
void PrintMatrix2(int[][] matrix)
{
    for (int i = 0; i < matrix.Length; i++)
    {
        for (int j = 0; j < matrix[0].Length; j++)
        {
            Console.Write(matrix[i][j] + " ");
        }
        Console.WriteLine();
    }
}
void PrintMatrix3(char[,] matrix)
{
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            Console.Write(matrix[i, j]);
        }
        Console.WriteLine();
    }
}

void PrintList(int[] arr)
{
    for (int i = 0; i < arr.GetLength(0); i++)
    {
        Console.Write(arr[i] + " ");
    }
    Console.WriteLine();
}
void PrintListArray(List<int[]> data)
{
    for (int i = 0; i < data.Count; i++)
    {
        for (int j = 0; j < data[i].Count(); j++)
        {
            Console.Write(data[i][j] + " ");
        }
        Console.WriteLine();
    }
}
void PrintListArray2(List<List<string>> data)
{
    for (int i = 0; i < data.Count; i++)
    {
        for (int j = 0; j < data[i].Count(); j++)
        {
            Console.Write(data[i][j] + " ");
        }
        Console.WriteLine();
    }
}
void PrintListArray3(List<List<int>> data)
{
    for (int i = 0; i < data.Count; i++)
    {
        for (int j = 0; j < data[i].Count(); j++)
        {
            Console.Write(data[i][j] + " ");
        }
        Console.WriteLine();
    }
}
void PrintListArray4(List<int> data)
{
    for (int i = 0; i < data.Count; i++)
    {
        Console.Write(data[i] + " ");
    }
    Console.WriteLine();
}
void PrintListArray5(List<string> data)
{
    for (int i = 0; i < data.Count; i++)
    {
        Console.WriteLine(data[i] + " ");
    }
}
void PrintListArray6(List<(int, int)> data)
{
    for (int i = 0; i < data.Count; i++)
    {
        Console.Write(data[i].Item1 + ", " + data[i].Item2 + " | ");
    }
}
void PrintListArray7(List<List<List<char>>> data)
{
    for (int i = 0; i < data.Count; i++)
    {
        for (int j = 0; j < data[i].Count(); j++)
        {
            Console.Write("\"");
            for (int k = 0; k < data[i][j].Count(); k++)
            {
                Console.Write(data[i][j][k]);
            }
            Console.Write("\"");
            Console.Write(", ");
        }
        Console.WriteLine();
    }
}
void PrintListArray8(List<List<char>> data)
{
    for (int i = 0; i < data.Count; i++)
    {
        for (int j = 0; j < data[i].Count(); j++)
        {
            Console.Write(data[i][j]);
        }
        Console.WriteLine();
    }
}

void PrintLinkedList(Node node)
{
    while (node != null)
    {
        Console.Write(node.Value + " ");
        node = node.Next;
    }
    Console.WriteLine();
}
void PrintLinkedList2(NodeRadom node)
{
    while (node != null)
    {
        Console.Write(node.Value + " ");
        node = node.Next;
    }
    Console.WriteLine();
}
void PrintLinkedListRandom(NodeRadom node)
{
    while (node != null)
    {
        Console.Write(node.Value + " ");
        node = node.Random;
    }
    Console.WriteLine();
}

void PrintTreeBFS(TreeNode node)
{
    Queue<TreeNode> queue = new Queue<TreeNode>();
    queue.Enqueue(node);

    while (queue.Count > 0)
    {
        var cNode = queue.Dequeue();

        if (cNode.Left != null)
            queue.Enqueue(cNode.Left);
        if (cNode.Right != null)
            queue.Enqueue(cNode.Right);

        Console.Write(cNode.Value + " ");
    }

    Console.WriteLine();
}

//int CoinChange(int[] coins, int amount)
//{
//    int max = amount + 1;
//    int[] dp = new int[max];

//    Array.Fill(dp, max);

//    dp[0] = 0;

//    foreach (int coin in coins)
//    {
//        for(int i = coin; i < max; i++)
//        {
//            dp[i] = Math.Min(dp[i], dp[i - coin] + 1);
//        }
//    }

//    return dp[amount] == max ? -1 : dp[amount];
//}

//int[] coins = new int[]
//{
//    1, 2, 5
//};

//Console.WriteLine("the number of coins is: " + CoinChange(coins, 6));

//bool ValidateBinarySearchTree(int[] tree)
//{
//    return DFS(tree, 0, int.MinValue, int.MaxValue);
//}

//bool DFS(int[] tree, int index, int min, int max)
//{
//    if (index > tree.GetLength(0) || tree[index] == -1) return true;

//    int value = tree[index];

//    if (value < min || value > max) return false;

//    int left = index * 2 + 1;
//    int right = index * 2 + 2;

//    return DFS(tree, left, min, value) && DFS(tree, right, value, max);
//}

//int[] tree = new int[]
//{
//    10, 5, 15, -1, -1, 11, 20
//};

//Console.WriteLine("the result is: " + ValidateBinarySearchTree(tree));

//Leetcode 300

//int LongestIncreasingSubsequence(int[] data)
//{
//    int[] dp = new int[data.Length];
//    dp[data.Length - 1] = 1;
//    int resul = 1;
//    for(int i = data.Length - 2; i >= 0; i--)
//    {
//        int max = 0;
//        for (int j = i + 1; j < data.Length; j++) {
//            if (data[i] < data[j])
//            {
//                max = Math.Max(max, dp[j] + 1);
//            }
//        }
//        dp[i] = max;
//        if(max > resul) resul = max;
//    }
//    return resul;
//}

////var data = new int[] { 0, 1, 0, 3, 2, 3 };


////var data = new int[] { 10, 9, 2, 5, 3, 7, 101, 18 };


//int[] data = { 5, 4, 3, 2, 1 };

//Console.WriteLine("The result is: " + LongestIncreasingSubsequence(data));

//Dictionary<string, List<string>> GroupAnagrams(string[] data)
//{
//    Dictionary<string, List<string>> res = new Dictionary<string, List<string>>();
//    for (int i = 0; i < data.GetLength(0); i++)
//    {
//        int[] key = new int[26];
//        Array.Fill(key, 0);

//        string str = data[i];
//        for (int j = 0; j < str.Length; j++)
//        {
//            key[str[j] - 'a'] += 1;
//        }
//        string strKey = string.Join("", key);
//        //for (int k = 0; k < key.Length; k++)
//        //{
//        //    strKey += key[k].ToString();
//        //}
//        if (!res.ContainsKey(strKey)) { 
//            res[strKey] = new List<string>();
//        }
//        res[strKey].Add(str);
//    }
//    return res;
//}

//string[] data = new string[]
//{
//    "eat", "tea", "tan", "ate", "nat", "bat"
//};

//var res = GroupAnagrams(data);

//foreach (var item in res.Keys)
//{
//    foreach (var word in res[item])
//    {
//        Console.Write(word + ", ");
//    }
//    Console.WriteLine();
//}

//int RemoveKDigits(string num, int k)
//{
//    List<char> sNum = num.ToList();
//    if (k >= sNum.Count) return 0;

//    for(int i = 0; i < k; i++)
//    {
//        if(i + k < sNum.Count)
//        {
//            if(sNum[i] < sNum[i + k])
//            {
//                char temp = sNum[i];
//                sNum[i] = sNum[i + k];
//                sNum[i + k] = temp;
//            }
//            else
//            {
//                break;
//            }
//        }
//    }

//    var res = string.Join("", sNum.GetRange(k, sNum.Count - k));

//    return int.Parse(res);
//}

//Console.WriteLine("the min is: " +  RemoveKDigits("999981234", 4));

//int[,] SetMatrixZeroes(int[,] matrix)
//{
//    int row = matrix.GetLength(0);
//    int col = matrix.GetLength(1);
//    bool first_row_contain_0 = false;
//    bool first_col_contain_0 = false;

//    for(int i = 0; i < col; i++)
//    {
//        if (matrix[0, i] == 0)
//        {
//            first_row_contain_0 = true;
//            break;
//        }
//    }
//    for (int i = 0; i < row; i++)
//    {
//        if (matrix[i, 0] == 0)
//        {
//            first_col_contain_0 = true;
//            break;
//        }
//    }

//    for (int i = 1; i < row; i++)
//    {
//        for (int j = 1; j < col; j++)
//        {
//            if(matrix[i, j] == 0){
//                matrix[i, 0] = 0;
//                matrix[0, j] = 0;
//            }
//        }
//    }

//    for(int i = 0; i < row; i++)
//    {
//        if (matrix[i, 0] == 0)
//        {
//            for(int j = 1;  j < col; j++)
//            {
//                matrix[i, j] = 0;
//            }
//        }
//    }

//    for (int i = 0; i < col; i++)
//    {
//        if (matrix[0, i] == 0)
//        {
//            for (int j = 1; j < row; j++)
//            {
//                matrix[j, i] = 0;
//            }
//        }
//    }
//    if (first_row_contain_0)
//    {
//        for(int i =0; i<col; i++)
//        {
//            matrix[0, i] = 0;
//        }
//    }
//    if (first_col_contain_0)
//    {
//        for (int i = 0; i < row; i++)
//        {
//            matrix[i, 0] = 0;
//        }
//    }

//    return matrix;
//}

//var matrix = new int[,]
//{
//    {1, 1, 1 },
//    {1, 0, 1 },
//    {1, 1, 1 }
//};

//var res = SetMatrixZeroes(matrix);

//PrintMatrix(res);

//List<int[]> MergeIntervals(int[][] intervals)
//{
//    Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));

//    List<int[]> res = new List<int[]>();

//    foreach (var interval in intervals)
//    {
//        if (res.Count == 0 || res[^1][1] < interval[0])
//        {
//            res.Add(interval);
//        }
//        else
//        {
//            res[^1][1] = Math.Max(res[^1][1], interval[1]);
//        }
//    }

//    return res;
//}

//int[][] intervals = new int[][]
//{
//    new int[]{1, 3 },
//    new int[]{2,6 },
//    new int[]{8,10 },
//    new int[]{7, 18 }
//};

//var res = MergeIntervals(intervals);

//PrintListArray(res);

//void SpiralMatrix(int[,] matrix)
//{
//    int left = 0, right = matrix.GetLength(1) - 1;
//    int top = 0, bottom = matrix.GetLength(0) - 1;

//    while (left <= right && top <= bottom)
//    {
//        for(int i = left; i <= right; i++)
//        {
//            Console.Write(matrix[top, i] + " ");
//        }
//        top += 1;
//        for(int i = top; i <= bottom; i++)
//        {
//            Console.Write(matrix[i, right] + " ");
//        }
//        right -= 1;
//        if(top <= bottom)
//        {
//            for (int i = right; i >= left; i--)
//            {
//                Console.Write(matrix[bottom, i] + " ");
//            }
//            bottom -= 1;
//        }
//        if(left <= right)
//        {
//            for (int i = bottom; i >= top; i--)
//            {
//                Console.Write(matrix[i, left] + " ");
//            }
//            left += 1;
//        }
//    }
//}

//int[,] matrix = new int[,]
//{
//    {1, 2, 3, 4 },
//    {5, 6, 7, 8 },
//    {9, 10, 11, 12 }
//};

//SpiralMatrix(matrix);

//double MedianofTwoSortedArrays(int[] nums1, int[] nums2)
//{
//    int x = nums1.Length;
//    int y = nums2.Length;
//    if(x > y)
//    {
//        return MedianofTwoSortedArrays(nums2, nums1);
//    }
//    int low = 0, high = x;
//    while(low <= high)
//    {
//        int midX = (low + high) / 2;
//        int midY = (x + y + 1) / 2 - midX;

//        int maxLeftX = midX == 0 ? int.MinValue : nums1[midX - 1];
//        int minRightX = midX == x ? int.MaxValue : nums1[midX];
//        int maxLeftY = midY == 0 ? int.MinValue : nums2[midY - 1];
//        int minRightY = midY == y ? int.MaxValue : nums2[midY];

//        if(maxLeftX <= minRightY && maxLeftY <= minRightX)
//        {
//            if((x + y) % 2 == 0)
//            {
//                return (double)(Math.Max(maxLeftY, maxLeftY) + Math.Min(minRightX, minRightY)) / 2;
//            }
//            else
//            {
//                return (double)Math.Max(maxLeftX, maxLeftY);
//            }
//        }
//        else if(maxLeftX > minRightY)
//        {
//            high = midX - 1;
//        }
//        else
//        {
//            low = midX + 1;
//        }
//    }

//    throw new ArgumentException("Input arrays are not sorted or invalid.");
//}

////int[] nums1 = [1, 2, 3, 4, 5, 6, 7, 8];
////int[] nums2 = [9, 10, 11];

//int[] nums1 = [1, 2, 3, 4, 5, 6, 7, 8];
//int[] nums2 = [1, 2, 3, 4];

//Console.WriteLine("The mediate is: " + MedianofTwoSortedArrays(nums1, nums2));

//IList<IList<int>> Subsets(int[] nums)
//{
//    var subsets = new List<IList<int>> { new List<int>() };

//    foreach (int num in nums)
//    {
//        int count = subsets.Count;

//        for (int i = 0; i < count; i++)
//        {
//            var subset = subsets[i].ToList();
//            subset.Add(num);
//            subsets.Add(subset);
//        }
//    }

//    return subsets;
//}

//var xxx = Subsets(new int[] { 1, 2, 3 });

//Console.WriteLine(xxx); ;


//string MinimumWindowSubstring(string s, string t)
//{
//    Dictionary<char, int> need = new Dictionary<char, int>();
//    Dictionary<char, int> have = new Dictionary<char, int>();
//    int minLength = int.MaxValue;
//    int index = 0;

//    int haveAmount = 0;
//    int pLeft = 0, pRight = 0;
//    int sLength = s.Length;

//    foreach (char c in t)
//    {
//        if (need.ContainsKey(c))
//        {
//            need[c] += 1;
//        }
//        else
//        {
//            need[c] = 1;
//        }
//    }
//    int needAmount = need.Count;

//    while (pRight < sLength)
//    {
//        char cChar = s[pRight];

//        if (have.ContainsKey(cChar))
//        {
//            have[cChar]++;
//        }
//        else
//        {
//            have[cChar] = 1;
//        }

//        if (need.ContainsKey(cChar) && have[cChar] == need[cChar]) haveAmount++;

//        while(haveAmount == needAmount)
//        {
//            int cLength = pRight - pLeft + 1;
//            if(cLength < minLength)
//            {
//                minLength = cLength;
//                index = pLeft;
//            }

//            char c = s[pLeft];
//            have[c]--;
//            if (need.ContainsKey(c) && have[c] < need[c])
//            {
//                haveAmount--;
//            }
//            pLeft++;
//        }
//        pRight++;
//    }

//    return s.Substring(index, minLength);
//}

//string s = "aaflslflsldkalskaaa";
//string t = "aaa";

//Console.WriteLine("the sub is: " + MinimumWindowSubstring(s, t));

//int UniquePaths(int m, int n)
//{
//    int[][] paths = new int[m][];
//    for(int i = 0; i < m; i++)
//    {
//        paths[i] = new int[n];
//    }

//    for (int i = 0; i < m; i++)
//    {
//        paths[i][0] = 1;
//    }
//    for (int i = 0; i < n; i++)
//    {
//        paths[0][i] = 1;
//    }

//    for(int i = 1; i < m; i++)
//    {
//        for(int j = 1; j < n; j++)
//        {
//            paths[i][j] = paths[i - 1][j] + paths[i][j - 1];
//        }
//    }

//    return paths[m - 1][n - 1];
//}

//Console.WriteLine("The result is: " + UniquePaths(3, 7));


//int[][] RotateImage(int[][] matrix)
//{
//    int left = 0;
//    int right = matrix.Length - 1;
//    int top = 0;
//    int bottom = matrix[0].Length - 1;

//    while (left < right) { 
//        for(int i = left; i < right; i++)
//        {
//            int temp = matrix[top + i][left];
//            matrix[top + i][left] = matrix[bottom][left + i];
//            matrix[bottom][left + i] = matrix[bottom - i][right];
//            matrix[bottom - i][right] = matrix[top][right - i];
//            matrix[top][right - i] = temp;
//        }
//        left++;
//        right--;
//        top++;
//        bottom--;
//    }
//    return matrix;
//}

//int[][] matrix = new int[3][]
//{
//   new int[]{1, 2, 3 },
//   new int[]{4, 5, 6 },
//   new int[]{7, 8, 9 }
//};

//PrintMatrix2(RotateImage(matrix));

//List<List<string>> Partition(string s)
//{
//    var res = new List<List<string>>();
//    int n = s.Length;
//    bool[,] dp = new bool[n, n];

//    for(int end = 0; end < n; end++)
//    {
//        for(int start = 0; start <= end; start++)
//        {
//            if (s[start] == s[end] && (start - end <= 2 || dp[start + 1, end - 1] == true))
//            {
//                dp[start, end] = true;
//            }
//        }
//    }

//    BackTracking(0, s, dp, new List<string>(), res);

//    return res;
//}

//void BackTracking(int start, string s, bool[,] dp, List<string> path, List<List<string>> res)
//{
//    if(start == s.Length)
//    {
//        res.Add(path.ToList());
//        return;
//    }

//    for(int end = start; end < s.Length; end++)
//    {
//        if (dp[start, end] == true)
//        {
//            path.Add(s.Substring(start, end - start + 1));
//            BackTracking(end + 1, s, dp, path, res);
//            path.RemoveAt(path.Count - 1);
//        }
//    }
//}

//var data = Partition("aab");
//PrintListArray2(data);

//List<List<int>> PermutationsUnique(List<int> nums)
//{
//    var res = new List<List<int>>();
//    Dictionary<int, int> count = new Dictionary<int, int>();
//    foreach (var num in nums)
//    {
//        {
//            if (!count.ContainsKey(num))
//            {
//                count[num] = 1;
//            }
//            else
//            {
//                count[num]++;
//            }
//        }
//    }

//    BackTracking(nums, count, new List<int>(), res);

//    return res;
//}

//void BackTracking(List<int> nums, Dictionary<int, int> count, List<int> path, List<List<int>> res)
//{
//    if (nums.Count == path.Count)
//    {
//        res.Add(path.ToList());
//        return;
//    }

//    foreach (var num in count.Keys)
//    {
//        if (count[num] > 0)
//        {
//            path.Add(num);
//            count[num]--;

//            BackTracking(nums, count, path, res);

//            count[num]++;
//            path.RemoveAt(path.Count - 1);
//        }
//    }
//}

//PrintListArray3(PermutationsUnique(new List<int>() { 1, 1, 2 }));

//Node FindMid(Node node, Node? stop = null)
//{
//    Node mid = node;
//    Node end = node;
//    while(end.Next != stop && end.Next.Next != stop)
//    {
//        mid = mid.Next;
//        end = end.Next.Next;
//    }

//    return mid;
//}


Node node1 = new Node(1);
Node node2 = new Node(2);
node1.Next = node2;
Node node3 = new Node(3);
node2.Next = node3;
Node node4 = new Node(4);
node3.Next = node4;
Node node5 = new Node(5);
node4.Next = node5;
Node node6 = new Node(6);
node5.Next = node6;


//Node SortList(Node head)
//{
//    if (head == null || head.Next == null) return head;

//    var mid = FindMid(head);

//    var left = head;
//    var right = mid.Next;
//    mid.Next = null;

//    var pLeft = SortList(left);
//    var pRight = SortList(right);

//    return MergeSort(pLeft, pRight);
//}

//Node MergeSort(Node left,  Node right)
//{
//    Node dummy = new Node(0);
//    var tail = dummy;

//    while (left != null && right != null)
//    {
//        if (left.Value < right.Value)
//        {
//            tail.Next = left;
//            left = left.Next;
//        }
//        else
//        {
//            tail.Next = right;
//            right = right.Next;
//        }
//        tail = tail.Next;
//    }

//    tail.Next = left != null ? left : right;

//    return dummy.Next;
//}


//var x = SortList(node1);

//PrintLinkedList(x);

//double FindMedianfromDataStream(int[] nums)
//{
//    PriorityQueue<int, int> largePath = new PriorityQueue<int, int>();
//    PriorityQueue<int, int> smallPath = new PriorityQueue<int, int>();

//    for (int i = 0; i < nums.Length; i++)
//    {
//        int num = nums[i];
//        smallPath.Enqueue(num, num * -1);

//        num = smallPath.Dequeue();
//        largePath.Enqueue(num, num);

//        if (smallPath.Count < largePath.Count)
//        {
//            num = largePath.Dequeue();
//            smallPath.Enqueue(num, num * -1);
//        } 
//    }

//    if(nums.Length % 2 == 0)
//    {
//        return (double)(smallPath.Peek() + largePath.Peek()) / 2;
//    }
//    else
//    {
//        return (double)smallPath.Peek();
//    }
//}

//int[] nums = new int[] { 4, 2, 6, 8 };

//Console.WriteLine("the median is: " + FindMedianfromDataStream(nums));

//void InvertBinaryTree(TreeNode? node)
//{
//    if (node == null) return;

//    var temp = node.Left;
//    node.Left = node.Right;
//    node.Right = temp;

//    InvertBinaryTree(node.Left);
//    InvertBinaryTree(node.Right);
//}

TreeNode treeNode1 = new TreeNode(1);
TreeNode treeNode3 = new TreeNode(3);
TreeNode treeNode2 = new TreeNode(2);
treeNode2.Left = treeNode1;
treeNode2.Right = treeNode3;

TreeNode treeNode6 = new TreeNode(6);
TreeNode treeNode9 = new TreeNode(9);
TreeNode treeNode7 = new TreeNode(7);
treeNode7.Left = treeNode6;
treeNode7.Right = treeNode9;

TreeNode treeNode4 = new TreeNode(4);

treeNode4.Right = treeNode7;
treeNode4.Left = treeNode2;


//PrintTreeBFS(node4);

//InvertBinaryTree(node4);

//PrintTreeBFS(node4);

//List<int> BinaryTreeRightSideView(TreeNode node)
//{
//    Queue<TreeNode> treeNodes = new Queue<TreeNode>();
//    treeNodes.Enqueue(node);
//    List<int> mostRight = new List<int>();
//    int cLayer = 0;

//    while (treeNodes.Count > 0) {
//        cLayer = treeNodes.Count();

//        for (int i = 0; i < cLayer; i++) { 
//            var cNode = treeNodes.Dequeue();
//            if (cNode.Left != null) treeNodes.Enqueue(cNode.Left);
//            if(cNode.Right != null) treeNodes.Enqueue(cNode.Right);

//            if(i == cLayer - 1) mostRight.Add(cNode.Value);
//        }
//    }

//    return mostRight;
//}

//PrintTreeBFS(treeNode4);

//PrintListArray4(BinaryTreeRightSideView(treeNode4));

//Node PartitionList(Node? node, int x)
//{
//    if (node == null) return node;

//    Node leftHead = new Node(0);
//    Node left = leftHead;
//    Node rightHead = new Node(0);
//    Node right = rightHead;

//    while(node != null)
//    {
//        if(node.Value < x)
//        {
//            left.Next = node;
//            left = left.Next;
//        }
//        else
//        {
//            right.Next = node;
//            right = right.Next;
//        }
//        node = node.Next;
//    }

//    right.Next = null;
//    left.Next = rightHead.Next;

//    return leftHead.Next;
//}

//PrintLinkedList(node1);

//var x = PartitionList(node1, 3);

//PrintLinkedList(x);

//NodeList CloneGraph(NodeList node)
//{
//    HashSet<NodeList> clone = new HashSet<NodeList>();

//    NodeList copied = new NodeList(node.Value);

//    clone.Add(node);

//    CopyNodeList(node, copied, clone);

//    return copied;
//}

//void CopyNodeList(NodeList origin, NodeList newOne, HashSet<NodeList> clone)
//{
//    if (origin.neighbor == null) return;

//    foreach (var node in origin.neighbor)
//    {
//        if (!clone.Contains(node))
//        {
//            NodeList cNode = new NodeList(node.Value);
//            newOne.neighbor.Add(cNode);

//            CopyNodeList(node, cNode, clone);
//            clone.Add(node);
//        }
//    }
//}

//NodeList nodeList1 = new NodeList(1);
//NodeList nodeList2 = new NodeList(2);
//NodeList nodeList3 = new NodeList(3);
//nodeList1.neighbor.Add(nodeList2);
//nodeList1.neighbor.Add(nodeList3);

//nodeList2.neighbor.Add(nodeList1);

//NodeList nodeList4 = new NodeList(4);
//nodeList2.neighbor.Add(nodeList4);

//NodeList nodeList5 = new NodeList(5);
//NodeList nodeList6 = new NodeList(6);

//nodeList3.neighbor.Add(nodeList5);
//nodeList3.neighbor.Add(nodeList6);

//var res = CloneGraph(nodeList1);

//Console.WriteLine(res);


//bool RegularExpressionMatching(string s, string p)
//{
//    Dictionary<string, bool> dp = new Dictionary<string, bool>();
//    return checkLetter(s, p, 0, 0, dp);
//}

//bool checkLetter(string s, string p, int i, int j, Dictionary<string, bool> dp)
//{
//    string key = $"{i}{j}";

//    if (i >= s.Length && j >= p.Length) return true;
//    if (j >= p.Length) return false;

//    bool match = i < s.Length && (s[i] == p[j] || p[j] == '.');

//    if (j + 1 < p.Length && p[j + 1] == '*')
//    {
//        return checkLetter(s, p, i, j + 2, dp) || (match && checkLetter(s, p, i + 1, j, dp));
//    }

//    if (match)
//    {
//        return checkLetter(s, p, i + 1, j + 1, dp);
//    }

//    return false;
//}

//Console.WriteLine( RegularExpressionMatching("aab", "a*a*b"));

//TreeNode MergeTwoBinaryTrees(TreeNode? root1, TreeNode? root2)
//{
//    if (root1 == null && root2 == null) return null;

//    int left = root1 == null ? 0 : root1.Value;
//    int right = root2 == null ? 0 : root2.Value;

//    var newTree = new TreeNode(left + right);

//    newTree.Left = MergeTwoBinaryTrees(root1?.Left, root2?.Left);
//    newTree.Right = MergeTwoBinaryTrees(root1?.Right, root2?.Right);

//    return newTree;
//}

//var newTree = MergeTwoBinaryTrees(treeNode4, treeNode4);

//Console.WriteLine(newTree);

//int[] FirstandLastPositionofElementinSortedArray(int[] data, int target)
//{
//    int[] result = new int[2] { -1, -1 };
//    int left = 0;
//    int right = data.Length - 1;
//    int mid = (right - left) / 2 + left;
//    int? rightStart = null;
//    int? rightEnd = null;

//    while (right >= left)
//    {
//        if (data[mid] == target)
//        {

//            if (mid + 1 < data.Length && data[mid + 1] == target)
//            {
//                if (rightStart == null)
//                {
//                    rightStart = mid + 1;
//                    rightEnd = right;
//                }
//            }
//            else if (mid + 1 < data.Length && data[mid + 1] != target && rightStart == null)
//            {
//                result[1] = mid;
//            }

//            if (mid - 1 > 0 && data[mid -1] == target)
//            {
//                right = mid - 1;
//            }
//            else
//            {
//                result[0] = mid;
//                left = mid + 1;
//            }

//        }
//        else
//        if (data[mid] < target)
//        {
//            left = mid + 1;
//        }
//        else if (data[mid] > target)
//        {
//            right = mid - 1;
//        }

//        mid = (right - left) / 2 + left;
//    }

//    if(rightStart != null)
//    {
//        left = rightStart.Value;
//        right = rightEnd.Value;

//        mid = (right - left) / 2 + left;
//    }

//    while (right >= left)
//    {
//        if (data[mid] == target)
//        {

//            if (mid + 1 < data.Length && data[mid + 1] == target)
//            {
//                left = mid + 1;
//            }
//            else
//            {
//                result[1] = mid;
//                right = mid - 1;
//            }

//        }else
//        if (data[mid] < target)
//        {
//            left = mid + 1;
//        }
//        else if (data[mid] > target)
//        {
//            right = mid - 1;
//        }


//            mid = (right - left) / 2 + left;
//    }


//    return result;
//}


//int[] data = new int[] { 1,  7, 8 };

//var res = FirstandLastPositionofElementinSortedArray(data, 7);

//Console.WriteLine("the result is : " + res);

//List<string> GenerateParentheses(int nums)
//{
//    Dictionary<string, string> dp = new Dictionary<string, string>();
//    List<char> path = new List<char>();
//    List<string> res = new List<string>();
//    backTracking(nums, 0, 0, path, res);

//    return res;
//}

//void backTracking(int nums, int open, int close, List<char> path, List<string> res)
//{
//    if (close == open && close == nums)
//    {
//        res.Add(string.Join("", path));
//        return;
//    }

//    if (open < nums)
//    {
//        path.Add('(');
//        backTracking(nums, open + 1, close, path, res);
//        path.RemoveAt(path.Count - 1);
//    }
//    if (close < open)
//    {
//        path.Add(')');
//        backTracking(nums, open, close + 1, path, res);
//        path.RemoveAt(path.Count - 1);
//    }
//}

//var res = GenerateParentheses(3);

//PrintListArray5(res);

//Console.WriteLine();

//int KthSmallestElementinaBST(TreeNode root, int k)
//{
//    List<int> result = new List<int>();
//    FindTopKey(root, k, result);

//    return result[k - 1];
//}

//void FindTopKey(TreeNode root, int k, List<int> res)
//{
//    if(root == null || res.Count >= k) return;

//    FindTopKey(root.Left, k, res);
//    res.Add(root.Value);
//    FindTopKey(root.Right, k, res);
//}


//Console.WriteLine("the kth value is: " + KthSmallestElementinaBST(treeNode4, 3));

//List<string> LetterCombinationsofaPhoneNumber(string numbers)
//{
//    List<string> result = new List<string>();
//    if (numbers.Length == 0) return result;
//    Dictionary<char, string> dic = new Dictionary<char, string>();
//    dic['2'] = "abc";
//    dic['3'] = "def";
//    dic['4'] = "ghi";
//    dic['5'] = "jkl";
//    dic['6'] = "mno";
//    dic['7'] = "pqrs";
//    dic['8'] = "tuv";
//    dic['9'] = "wxyz";

//    List<string> res = new List<string>();

//    CombineLetter2(numbers, 0, dic, "", res);

//    return res;
//}

//void CombineLetter2(string numbers, int i, Dictionary<char, string> dic, string prev, List<string> res)
//{
//    if(prev.Length == numbers.Length)
//    {
//        res.Add(prev.ToString());
//        return;
//    }

//    string c = dic[numbers[i]];

//    foreach (var item in c)
//    {
//        CombineLetter2(numbers, i + 1, dic, prev + item, res);
//    }
//}

//var x = LetterCombinationsofaPhoneNumber("23");

//PrintListArray5(x);
//Console.WriteLine();

//List<int> Asteroidscollision(List<int> asteroids)
//{
//    List<int> result = new List<int>();

//    for (int i = 0; i < asteroids.Count; i++)
//    {
//        int currentAsteroid = asteroids[i];

//        while (true)
//        {
//            if (result.Count == 0)
//            {
//                result.Add(currentAsteroid);
//                break;
//            }
//            else
//            {
//                int prevAsteroid = result[result.Count - 1];
//                if (Math.Abs(prevAsteroid) == Math.Abs(currentAsteroid))
//                {
//                    result.RemoveAt(result.Count - 1);
//                    break;
//                }
//                else if (prevAsteroid > 0 && currentAsteroid < 0)
//                {
//                    if (Math.Abs(prevAsteroid) < Math.Abs(currentAsteroid))
//                    {
//                        result.RemoveAt(result.Count - 1);
//                        continue;
//                    }
//                    else if (Math.Abs(prevAsteroid) > Math.Abs(currentAsteroid))
//                    {
//                        break;
//                    }
//                }
//                else
//                {
//                    result.Add(currentAsteroid);
//                    break;
//                }

//            }

//        }
//    }

//    return result;
//}

//PrintListArray4(Asteroidscollision(new List<int>() { 10, 2, -5 }));

//void findDiameter()
//{
//    int maxLength = 0;
//    int DiameterofaBinaryTree(TreeNode node)
//    {
//        if (node == null) return 0;

//        int left = node.Left == null ? 0 : 1 + DiameterofaBinaryTree(node.Left);
//        int right = node.Right == null ? 0 : 1 + DiameterofaBinaryTree(node.Right);

//        maxLength = Math.Max(maxLength, left + right);

//        return left > right ? left : right;
//    }

//    DiameterofaBinaryTree(treeNode4);

//    Console.WriteLine(maxLength);
//}

//findDiameter();

//TreeNode treeNode1 = new TreeNode(1);
//TreeNode treeNode2 = new TreeNode(2);
//treeNode2.Left = treeNode1;


//TreeNode treeNode3 = new TreeNode(3);
//TreeNode treeNode7 = new TreeNode(7);
//treeNode7.Right = treeNode3;

//TreeNode treeNode4 = new TreeNode(4);

//treeNode4.Right = treeNode7;
//treeNode4.Left = treeNode2;

//int HouseRobberIII(TreeNode root)
//{

//    (int with, int without) GoDeepDive(TreeNode? node, int level)
//    {
//        if (node == null) return (0, 0);

//        (int lwith, int lwithout) = GoDeepDive(node.Left, level + 1);
//        (int rwith, int rwithout) = GoDeepDive(node.Right, level + 1);

//        int with = node.Value + lwithout + rwithout;
//        int without = Math.Max(lwith, lwithout) + Math.Max(rwith, rwithout);
//        return (with, without);
//    }

//    (int with, int without)  = GoDeepDive(root, 0);

//    return Math.Max(with, without);
//}

//int rob = HouseRobberIII(treeNode4);

//Console.WriteLine("the max you can rob tonight is: " + rob);

//int IslandPerimeter(int[,] grid)
//{
//    int perimeter = 0;
//    HashSet<string> visited = new HashSet<string>();
//    Queue<(int, int)> waiting = new Queue<(int, int)>();
//    int row = grid.GetLength(0);
//    int col = grid.GetLength(1);

//    for (int i = 0; i < row; i++)
//    {
//        for (int j = 0; j < col; j++)
//        {
//            if (grid[i, j] == 1)
//            {
//                waiting.Enqueue((i, j));
//                visited.Add($"{i},{j}");
//                break;
//            }
//        }
//        if (waiting.Count > 0) break;
//    }

//    int[][] directions = new int[4][]
//    {
//        new int[2]{1, 0 },
//        new int[2]{0, 1 },
//        new int[2]{-1, 0 },
//        new int[2]{0, -1 }
//    };

//    while (waiting.Count > 0)
//    {
//        (int crow, int ccol) = waiting.Dequeue();

//        foreach (var dir in directions)
//        {
//            int newRow = crow + dir[0];
//            int newCol = ccol + dir[1];

//            if (newRow < 0 || newRow >= row || newCol < 0 || newCol >= col || grid[newRow, newCol] == 0) perimeter++;
//            else if (!visited.Contains($"{newRow},{newCol}"))
//            {
//                waiting.Enqueue((newRow, newCol));
//                visited.Add($"{newRow},{newCol}");
//            }

//        }

//    }
//    return perimeter;
//}


//int[,] grid = new int[,]
//{
//    {0, 1, 0, 0},
//    {1, 1, 1, 0 },
//    {0, 1, 0, 0 },
//    {1, 1, 0, 0 }
//};

//int[,] grid2 = new int[,]
//{
//    {1, 1},
//    {1, 1}
//};

//int res = IslandPerimeter(grid2);

//Console.WriteLine("The perimeter is: " + res);

//bool IsSubsequence(string s, string t)
//{
//    int sPointer = 0;
//    int tPointer = 0;
//    while (tPointer < t.Length)
//    {
//        if (sPointer == s.Length) break;
//        if (s[sPointer] == t[tPointer])
//        {
//            sPointer++;
//        }
//        tPointer++;
//    }

//    return sPointer == s.Length ? true : false;
//}

//var res = IsSubsequence("abd", "ahbgdc");

//Console.WriteLine("The result is: " + res);

//int LongestCommonSubsequence(string text1, string text2)
//{
//    int[,] dp = new int[text2.Length + 1, text1.Length + 1];
//    int row = text2.Length;
//    int col = text1.Length;
//    for (int i = 0; i <= row; i++)
//    {
//        for (int j = 0; j <= col; j++)
//        {
//            dp[i, j] = 0;
//        }
//    }

//    for (int i = 1; i <= row; i++)
//    {
//        for (int j = 1; j <= col; j++)
//        {
//            if (text2[i - 1] == text1[j - 1])
//            {
//                dp[i, j] = dp[i - 1, j - 1] + 1;
//            }
//            else
//            {
//                dp[i,j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
//            }
//        }
//    }

//    return dp[row, col];
//}

//Console.WriteLine("the result is: " + LongestCommonSubsequence("abcdeb", "abc"));

//List<List<int>> BinaryTreeLevelOrderTraversal(TreeNode node)
//{
//    List<List<int>> data = new List<List<int>>();

//    LevelOrder(node, 0, data);

//    return data;
//}

//void LevelOrder(TreeNode? node,  int level, List<List<int>> data)
//{
//    if (node == null) return;

//    if (data.Count == level) data.Add(new List<int>());

//    data[level].Add(node.Value);

//    LevelOrder(node.Left, level + 1, data);
//    LevelOrder(node.Right, level + 1, data);
//}

//var res = BinaryTreeLevelOrderTraversal(treeNode4);

//PrintListArray3(res);

//NodeRadom CopyListwithRandomPointer(NodeRadom head)
//{
//    Dictionary<NodeRadom, int> mapOrigin = new Dictionary<NodeRadom, int>();
//    List<NodeRadom> mapCopy = new List<NodeRadom>();
//    NodeRadom? dummy = head;
//    NodeRadom copy = new NodeRadom(0);
//    int index = 0;

//    while (true)
//    {
//        if(dummy == null)
//        {
//            break;
//        }

//        mapOrigin[dummy] = index;
//        NodeRadom newNode = new NodeRadom(dummy.Value);
//        mapCopy.Add(newNode);

//        if (mapCopy.Count > 1) {
//            mapCopy[mapCopy.Count - 2].Next = newNode; 
//        }

//        dummy = dummy.Next;

//        index++;
//    }


//    foreach (var node in mapOrigin.Keys) {
//        var indexOrigin = mapOrigin[node];
//        var pointTo = node.Random;
//        var cNode = mapCopy[indexOrigin];
//        if (pointTo == null)
//        {
//            cNode.Random = null;
//        }
//        else
//        {
//            int pointToIndex = mapOrigin[pointTo];
//            cNode.Random = mapCopy[pointToIndex];
//        }
//    }

//    return mapCopy[0];
//}

//NodeRadom nodeRadom7 = new NodeRadom(7);
//NodeRadom nodeRadom13 = new NodeRadom(13);
//NodeRadom nodeRadom11 = new NodeRadom(11);
//NodeRadom nodeRadom10 = new NodeRadom(10);
//NodeRadom nodeRadom1 = new NodeRadom(1);
//nodeRadom7.Next = nodeRadom13;
//nodeRadom13.Next =  nodeRadom11;
//nodeRadom11.Next = nodeRadom10;
//nodeRadom10.Next = nodeRadom1;
//nodeRadom7.Random = null;
//nodeRadom13.Random = nodeRadom7;
//nodeRadom11.Random = nodeRadom1;
//nodeRadom10.Random = nodeRadom11;
//nodeRadom1.Random = nodeRadom7;

//var node = CopyListwithRandomPointer(nodeRadom7);

//Console.WriteLine();


//int TrappingRainWater(int[] height)
//{
//    int length = height.Length;
//    int left = 0;
//    int right = length - 1;
//    bool fromLeft = true;
//    int res = 0;
//    int currentHighestLeft = int.MinValue;
//    int currentHighestRight = int.MinValue;


//    while (left < right)
//    {
//        fromLeft = height[left] < height[right] ? true : false;

//        if (fromLeft)
//        {
//            if (height[left] < currentHighestLeft)
//            {
//                res += currentHighestLeft - height[left];
//            }
//            else
//            {
//                currentHighestLeft = height[left];
//            }
//            left++;
//        }
//        else
//        {
//            if (height[right] < currentHighestRight)
//            {
//                res += currentHighestRight - height[right];
//            }
//            else
//            {
//                currentHighestRight = height[right];
//            }
//            right--;
//        }
//    }

//    return res;
//}

//int[] heights = new int[]
//{
//    0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1
//};
//int[] heights = new int[]
//{
//    1,2,3,4,5
//};

//int[] heights = new int[]
//{
//    5,4,3,2,1
//};
//int[] heights = new int[]
//{
//    3,0,2
//};
//int[] heights = new int[]
//{
//    3,0,2
//};
//int[] heights = new int[]
//{

//};
//int[] heights = new int[]
//{
//    4
//};

//var res = TrappingRainWater(heights);

//Console.WriteLine("the traped is: " + res);


//bool JumpGame(int[] nums)
//{
//    int distance = 0;
//    for(int i = nums.Length - 1; i >= 0; i--)
//    {
//        if (nums[i] == 0)
//        {
//            distance++;
//        }
//        else
//        {
//            if(distance > 0)
//            {
//                if (nums[i] > distance) distance = 0;
//                else distance += 1;
//            }
//        }
//    }

//    return distance > 0 ? false : true;
//}

//int[] nums = { 2, 3, 1, 1, 4 };

//int[] nums = { 3, 2, 1, 0, 4 };


//int[] nums = { 0 };

//int[] nums = { 1, 0, 0 };

//int[] nums = { 5, 0, 0, 0, 0, 0, 0 };

//int[] nums = { 2, 0, 6, 1, 0, 0, 0 };

//int[] nums = { 3, 2, 1, 0, 0, 0, 1 };

//Console.WriteLine("Can jump is: " + JumpGame(nums));


string chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
int baseSize = 62;

//string Encode(long number)
//{
//    if (number == 0)
//        return chars[0].ToString();

//    StringBuilder sb = new StringBuilder();
//    while (number > 0)
//    {
//        int remainder = (int)(number % baseSize);
//        sb.Insert(0, chars[remainder]);
//        number /= baseSize;
//    }

//    return sb.ToString();
//}

//Encode(1000000);

//Dictionary<string, string> shortToLong = new Dictionary<string, string>();
//Dictionary<string, string> longToShort = new Dictionary<string, string>();

//string EncodingUrl(int order)
//{
//    if (order < 62) return chars[order].ToString();

//    StringBuilder sb = new StringBuilder();
//    int number = order;

//    while(order > 0)
//    {
//        int remain = order % 62;
//        sb.Append(chars[remain]);
//        number = number / 62;
//    }
//    return sb.ToString();
//}
//string root = "tinyurl.com";
//string GetTinyUrl(string url)
//{
//    if (longToShort.ContainsKey(url))
//    {
//        return root + "\\" + longToShort[url];
//    }

//    int order = longToShort.Count + 1;
//    string shortUrl = EncodingUrl(order);

//    longToShort[url] = shortUrl;
//    shortToLong[shortUrl] = url;

//    return shortUrl;
//}

//string GetUrl(string shortUrl)
//{
//    if (shortToLong.ContainsKey(shortUrl))
//    {
//        return shortToLong[shortUrl];
//    }
//    return "";
//}

//string shortUrl = GetTinyUrl("abcdef");
//string shortUrl2 = GetTinyUrl("abcdef2");

//Console.WriteLine(shortUrl);
//Console.WriteLine(shortUrl2);

//Console.WriteLine(GetUrl(shortUrl));
//Console.WriteLine(GetUrl(shortUrl2));

//Node RotateList(Node head, int k)
//{
//    if (k == 0) return head;

//    Node leftP = head, rightP = head;
//    int counter = 1;

//    while (rightP.Next != null)
//    {
//        if (counter > k)
//            leftP = leftP.Next;
//        rightP = rightP.Next;
//        counter++;
//    }



//    if(k == counter)
//    {
//        return head;
//    }else if (k < counter)
//    {
//        rightP.Next = head;
//        head = leftP.Next;
//        leftP.Next = null;
//    }
//    else
//    {
//        int end = k % counter;
//        leftP = head; rightP.Next = head;
//        for (int i = 0; i < end - 1; i++)
//        {
//            leftP = leftP.Next;
//        }

//        head = leftP.Next;
//        leftP.Next = null;
//    }

//    return head;
//}

//PrintLinkedList(node1);

//var res = RotateList(node1, 6);

//PrintLinkedList(res);

//string SimplifyPath(string path)
//{
//    if (path == "") return path;
//    List<string> parts = new List<string>();

//    var urlPart = path.Split('/');

//    for(int i = 0; i < urlPart.Length; i++)
//    {
//        string cPath = urlPart[i];
//        if (cPath.Length == 0 || (cPath.Length == 1 && cPath[0] == '.')) continue;
//        if(cPath.Length == 2 && cPath[0] == '.' && cPath[1] == '.')
//        {
//            if (parts.Count > 0)
//                parts.RemoveAt(parts.Count - 1);
//            continue;
//        }

//        parts.Add(cPath);
//    }
//    int remainParts = parts.Count;
//    string res = "/";

//    if (remainParts > 0)
//    {
//        res += string.Join("/", parts);
//    }

//    return res;
//}

//var res = SimplifyPath("/a/../b/../c/../");

//Console.WriteLine(res);

//int JumpGameII(int[] numbers)
//{
//    if (numbers.Length <= 1) return 0;
//    int length = numbers.Length;
//    int[] needSteps = new int[length];
//    Array.Fill(needSteps, 1);

//    for(int i = length - 2; i >= 0; i--)
//    {
//        int cVal = numbers[i];

//        if(i + cVal >= length - 1)
//        {
//            continue;
//        }
//        else
//        {
//            if(cVal == 0)
//            {
//                needSteps[i] = 0;
//            } else
//            {
//                int[] prevSteps = needSteps.Skip(i + 1).Take(cVal).ToArray();

//                prevSteps = prevSteps.Where(x => x != 0).ToArray();
//                if(prevSteps.Length > 0)
//                {
//                    int minToEnd = prevSteps.Min();

//                    needSteps[i] = minToEnd + 1;

//                }
//                else{ needSteps[i] = 0; }
//            }

//        }
//    }

//    return needSteps[0];
//}

//int[] numbers = new int[]
//{
//    2,3,1,1,4
//};

//int res = JumpGameII(numbers);

//Console.WriteLine("The min steps is: " + res);

//TreeNode ConstructBinaryTreefromInorderandPreorderTraversal(int[] preOrder, int[] inOrder)
//{
//    int lengthPre = preOrder.Length;
//    int lengthIn = inOrder.Length;
//    if (lengthIn != lengthPre || lengthPre == 0 || lengthIn == 0) return null;

//    TreeNode head = new TreeNode(preOrder[0]);

//    int takeLeftInOrder = Array.IndexOf(inOrder, preOrder[0]);

//    int takeLeftPreOrder = Array.IndexOf(preOrder, inOrder[0]);

//    head.Left = ConstructBinaryTreefromInorderandPreorderTraversal(
//        preOrder.Skip(1).Take(takeLeftPreOrder).ToArray(),
//        inOrder.Skip(0).Take(takeLeftInOrder).ToArray());

//    //if(takeLeftPreOrder + (lengthPre - takeLeftPreOrder - 1) < lengthPre 
//    //    && takeLeftInOrder + (lengthIn - takeLeftInOrder - 1) < lengthIn)

//        head.Right = ConstructBinaryTreefromInorderandPreorderTraversal(
//            preOrder.Skip(takeLeftPreOrder + 1).Take(lengthPre - takeLeftPreOrder).ToArray(),
//            inOrder.Skip(takeLeftInOrder + 1).Take(lengthIn - takeLeftInOrder).ToArray());

//    return head;
//}

//int[] preOrd = new int[]
//{
//    3, 9, 20, 15, 7
//};
//int[] inOrd = new int[]
//{
//    9, 3, 15, 20, 7
//};

//var root = ConstructBinaryTreefromInorderandPreorderTraversal(preOrd, inOrd);

//Console.WriteLine();

//bool ValidParentheses(string parentheses)
//{
//    if (parentheses == null) return false;

//    Dictionary<char, char> closeParentheses = new Dictionary<char, char>();
//    closeParentheses[')'] = '(';
//    closeParentheses[']'] = '[';
//    closeParentheses['}'] = '{';

//    Dictionary<char, int> usedOpenParentheses = new Dictionary<char, int>();
//    usedOpenParentheses['('] = 0;
//    usedOpenParentheses['['] = 0;
//    usedOpenParentheses['{'] = 0;

//    Stack<char> stack = new Stack<char>();

//    for(int i = 0; i <  parentheses.Length; i++)
//    {
//        char c = parentheses[i];

//        char referChar = c;
//        if(closeParentheses.ContainsKey(c)) referChar = closeParentheses[c];

//        if (usedOpenParentheses[referChar] <= 0 && closeParentheses.ContainsKey(c)) return false;
//        else if(closeParentheses.ContainsKey(c))
//        {
//            usedOpenParentheses[referChar] -= 1;
//        } else
//            if (usedOpenParentheses.ContainsKey(c)) usedOpenParentheses[c] += 1;

//        stack.Push(c);
//    }

//    foreach (var item in usedOpenParentheses.Keys)
//    {
//        if (usedOpenParentheses[item] > 0) return false;
//    }

//    return true;
//}

//var res = ValidParentheses("[{()}]");

//Console.WriteLine("the result is: " + res);

//List<int> SingleThreadedCPU(List<List<int>> tasks)
//{
//    int accessArriveTime = 0;
//    List<int> res = new List<int>();
//    if (tasks.Count == 0) return res;
//    Dictionary<List<int>, int> map = new Dictionary<List<int>, int>();
//    for(int i = 0; i  < tasks.Count; i++)
//    {
//        map[tasks[i]] = i;
//    }
//    tasks.Sort((a,b) => a[0].CompareTo(b[0]));
//    //first for index in task, second for process time
//    PriorityQueue<int, (int, int)> priorityQueue = new PriorityQueue<int, (int, int)>();
//    for(int i = 0; i < tasks.Count; i++)
//    {
//        bool isEnqueue = false;
//        List<int> current = tasks[i];
//        if(priorityQueue.Count == 0)
//        {
//            isEnqueue = true;
//            priorityQueue.Enqueue(i, (current[1], i));
//            if (tasks[i][0] > accessArriveTime) accessArriveTime = tasks[i][0];
//        }
//        if (i < tasks.Count() - 1 && tasks[i + 1][0] <= accessArriveTime)
//        {
//            if (!isEnqueue) priorityQueue.Enqueue(i, (current[1], i));
//            continue;
//        }
//        else
//        {
//            if (!isEnqueue) priorityQueue.Enqueue(i, (current[1], i));
//            while (priorityQueue.Count > 0)
//            {
//                int cIndex = priorityQueue.Dequeue();
//                List<int> processing = tasks[cIndex];
//                res.Add(map[processing]);
//                accessArriveTime += processing[1];
//                if (i < tasks.Count() - 1 && accessArriveTime >= tasks[i + 1][0]) break;
//            }
//        }
//    }
//    return res;
//}

//List<List<int>> tasks = new List<List<int>>()
//{
//    new List<int> {1, 2},
//    new List<int> {2, 4},
//    new List<int> {3, 2},
//    new List<int> {4, 1}
//};

//var res = SingleThreadedCPU(tasks);

//PrintListArray4(res);

//bool WordSearch(char[,] board, string word)
//{
//    if (word.Length == 0) return true;
//    HashSet<(int, int)> visisted = new HashSet<(int, int)>();

//    for(int i = 0; i < board.GetLength(0); i++)
//    {
//        for(int j = 0; j < board.GetLength(1); j++)
//        {
//            if (word[0] == board[i,j]) {
//                visisted.Add((i, j));
//                var res = backTracking(board, word, 1, i, j, visisted);
//                if (res == true) return res;
//                visisted.Remove((i, j));
//            }
//        }
//    }
//    return false;
//}
//int[][] directions = new int[4][]
//{
//        new int[] {0, 1 },
//        new int[] {0, -1 },
//        new int[] {1, 0 },
//        new int[] {-1, 0 }
//};

//bool backTracking(char[,] board, string word, int pos, int row, int col, HashSet<(int, int)> visisted)
//{
//    if (visisted.Count == word.Length) return true;
//    if (pos >= word.Length) return false ;

//    foreach (var item in directions)
//    {
//        int r = row + item[0];
//        int c = col + item[1];
//        if(r < 0 || c< 0 || r >= board.GetLength(0) || c >= board.GetLength(1)) continue;
//        if (board[r,c] == word[pos] && !visisted.Contains((r,c)))
//        {
//            visisted.Add((r, c));
//            pos += 1;
//            var res = backTracking(board, word, pos, r, c, visisted);
//            pos -= 1;
//            if (res) return res;
//            visisted.Remove((r, c));
//        }
//    }
//    return false;
//}

//char[,] board = new char[,] {
//    {'A', 'A', 'A', 'A'},
//    {'A', 'A', 'A', 'A'},
//    {'A', 'A', 'A', 'A'}
//};

//var res = WordSearch(board, "AAAAAAAAAAAAA");

//Console.WriteLine("The result is: " + res);

//string AddBinary(string a, string b)
//{
//    int carry = 0;
//    if (a.Length < b.Length) AddBinary(b, a);
//    string res = "";
//    int baseSize = 2;
//    int distance = a.Length - b.Length;

//    for(int i = a.Length - 1; i >= 0; i--)
//    {
//        char charA = a[i];
//        int numberA = charA - '0';
//        int numberB = 0;
//        if (i - distance >= 0)
//        {
//            char charB = b[i - distance];
//            numberB = charB - '0';
//        }
//        int total = numberA + numberB + carry;
//        int remain = total % baseSize;
//        res = remain + res;
//        if (total >= 2) carry = 1;
//        else carry = 0;
//    }
//    if (carry == 1) res = carry + res;

//    return res;
//}

//string a = "1111", b = "1111";

//var res = AddBinary(a, b);

//Console.WriteLine("the result is: " + res);

//int BrickWall(List<List<int>> brickWall)
//{
//    Dictionary<int, List<int>> gaps = new Dictionary<int, List<int>>();
//    int row = brickWall.Count();

//    int cRow = 0;
//    foreach (var item in brickWall)
//    {
//        int pos = 0;
//        for (int i = 0; i < item.Count - 1; i++) {
//            int brickLength = item[i];
//            pos = pos + brickLength;
//            if (!gaps.ContainsKey(pos)) gaps[pos] = new List<int>();
//            gaps[pos].Add(cRow);
//        }
//        cRow++;
//    }

//    int maxGap = 0;
//    foreach (var item in gaps.Keys) {
//        if (gaps[item].Count > maxGap) maxGap = gaps[item].Count;
//    }

//    return row - maxGap;
//}

//var brickWall = new List<List<int>> {
//    new List<int>{1,3,1},
//    new List<int>{2,3},
//    new List<int>{3,2},
//    new List<int>{1,1,3}
//};

//var res = BrickWall(brickWall);

//Console.WriteLine("The number of cross line is: " + res);


//Dictionary<char, NodeChar> trie = new Dictionary<char, NodeChar>();
//string alpha = "abcdefghijklmnopqrstuvwxyz";
//void Insert(string word)
//{
//    NodeChar cNode = new NodeChar(null);
//    char c = word[0];
//    var newNode = new NodeChar(c);
//    if (!trie.ContainsKey(c))
//    {
//        trie[c] = newNode;
//        cNode = newNode;
//    }

//    for (int i = 1; i < word.Length; i++)
//    {
//        c = word[i];
//        if (cNode.Next == null) cNode.Next = new Dictionary<char, NodeChar>();
//        if (!cNode.Next.ContainsKey(c))
//        {
//            newNode = new NodeChar(c);
//            cNode.Next[c] = newNode;
//            cNode = newNode;
//        }
//    }
//    cNode.isEnd = true;
//}

//bool Search(string word, bool isStartWith = true)
//{
//    NodeChar cNode = new NodeChar(null);
//    char c = word[0];
//    if (!trie.ContainsKey(c)) return false;
//    cNode = trie[c];

//    for (int i = 1; i < word.Length; i++) {
//        c = word[i];
//        if (cNode == null || cNode.Next == null || !cNode.Next.ContainsKey(c)) return false;
//        cNode = cNode.Next[c];
//    }

//    if(!isStartWith) return true; 
//    return cNode.isEnd == true ? true : false;
//}

//Insert("apple");

//var res = Search("apple");
//Console.WriteLine("the result is: " +  res);

//int FrequencyoftheMostFrequentElement(List<int> numbers, int k)
//{
//    int total = 0;
//    int left = 0; int right = 0;
//    int max = 0;
//    int windows = 0;

//    numbers.Sort((a, b) => a.CompareTo(b));

//    while (right < numbers.Count)
//    {
//        int currentRight = numbers[right];
//        windows = right - left + 1;
//        total += numbers[right];
//        if (windows * numbers[right] <= total + k)
//        {
//            if (windows > max) max = windows;
//            right++;
//        }
//        else
//        {
//            total -= numbers[left];
//            left++;
//        }
//    }

//    return max;
//}

//List<int> number = new List<int>()
//{1, 4, 8, 13}; 

//var res = FrequencyoftheMostFrequentElement(number, 5);

//Console.WriteLine("The max is: " + res);

//int networkDelayTime(List<List<int>> times, int k, int target)
//{
//    if(k == target && times.Count == 0) return 0;
//    Dictionary<int, List<List<int>>> map = new Dictionary<int, List<List<int>>>();
//    Queue<List<int>> waiting = new Queue<List<int>> ();
//    Dictionary<int, int> currentPoint = new Dictionary<int, int>();
//    int minDelay = int.MaxValue;
//    bool reachTarget = false;
//    HashSet<(int,int)> visited = new HashSet<(int, int)>();

//    foreach (var item in times)
//    {
//        if (!map.ContainsKey(item[0])) map[item[0]] = new List<List<int>>();
//        map[item[0]].Add(item);
//        currentPoint[item[0]] = 0;
//        currentPoint[item[1]] = 0;
//    }

//    if (!map.ContainsKey(k)) return -1;

//    foreach (var item in map[k]) {
//        waiting.Enqueue(item);
//    }

//    while( waiting.Count > 0)
//    {
//        var current = waiting.Dequeue();
//        int prevNode = current[0];
//        int prevPoint = currentPoint[prevNode];
//        int nextNode = current[1];
//        visited.Add((prevNode, nextNode));
//        int nextPoint = prevPoint + current[2];

//        if (currentPoint[nextNode] == 0)
//        {
//            currentPoint[nextNode] = nextPoint;
//        }
//        else
//        {
//            if(currentPoint[nextNode] >  nextPoint)
//                currentPoint[nextNode] = nextPoint;
//        }
//        if (nextNode == target && currentPoint[nextNode] < minDelay)
//        {
//            minDelay = currentPoint[nextNode];
//            reachTarget = true;
//        }
//        if (map.ContainsKey(current[1]))
//        {
//            var nextSteps = map[current[1]];
//            foreach (var item in nextSteps)
//            {
//                if (!visited.Contains((item[0],item[1])))
//                    waiting.Enqueue(item);
//            }
//        }
//    }

//    return reachTarget ? minDelay : -1;
//}

//List<List<int>> times = new List<List<int>> {
//    new List<int>{2, 1, 1},
//    new List<int>{2, 3, 1},
//    new List<int>{3, 4, 1}
//};

//var res = networkDelayTime(times, 2, 4);

//Console.WriteLine("The min delay is: " +  res);

//bool SameTree(TreeNode node1, TreeNode node2)
//{
//    if (node1 == null && node2 == null) return true;
//    if (node1?.Value != node2?.Value) return false;

//    if(node1.Value == node2.Value)
//    {
//        return SameTree(node1.Left, node2.Left) && SameTree(node1.Right, node2.Right);
//    }
//    else
//    {
//        return false;
//    }
//}

//var res = SameTree(treeNode4, null);

//Console.WriteLine("the result is: " + res);

//int GasStation(List<int> gas, List<int> cost)
//{
//    if (gas.Sum() < cost.Sum()) return -1;
//    int currentRemain = 0;
//    bool findOne = false;
//    int currentIndex = 0;
//    List<int> remains = new List<int>();
//    bool firstRow = true;

//    for (int i = 0; i < gas.Count; i++) remains.Add(gas[i] - cost[i]);

//    for (int i = 0; i < remains.Count; i++)
//    {
//        if (remains[i] >= 0)
//        {
//            currentIndex = i;

//            while (true)
//            {
//                currentRemain += remains[currentIndex];
//                if (currentRemain < 0) break;
//                if (currentIndex == i && firstRow != true)
//                {
//                    findOne = true;
//                    break;
//                }

//                currentIndex += 1;
//                if (currentIndex == remains.Count)
//                {
//                    currentIndex = 0;
//                    firstRow = false;
//                }
//            }
//        }

//        if (findOne) return i;
//    }

//    return -1;
//}

//List<int> gas = new List<int> { 5 };
//List<int> cost = new List<int> { 4 };
////                               1, 2, -5, 3, 3

//var res = GasStation(gas, cost);

//Console.WriteLine("the index is: "  +  res);


//PriorityQueue<int, int> remainSeats = new PriorityQueue<int, int>();
//HashSet<int> seats = new HashSet<int>();

//void SeatManager(int available)
//{
//    for (int i = 1; i <= available; i++)
//    {
//        remainSeats.Enqueue(i, i);
//    }
//}

//int? Reserve()
//{
//    if (remainSeats.Count > 0)
//    {
//        int seat =  remainSeats.Dequeue();
//        seats.Remove(seat);
//        return seat;
//    }
//    return null;
//}

//void unReserve(int seatNumber)
//{
//    if (!seats.Contains(seatNumber))
//    {
//        remainSeats.Enqueue(seatNumber, seatNumber);
//        seats.Add(seatNumber);
//    }
//}

//SeatManager(5);
//Console.WriteLine(Reserve());
//Console.WriteLine(Reserve());
//unReserve(2);
//Console.WriteLine(Reserve());
//Console.WriteLine(Reserve());
//Console.WriteLine(Reserve());
//Console.WriteLine(Reserve());
//unReserve(5);
//unReserve(5);
//Console.WriteLine();
//int remain = remainSeats.Count;
//for(int i = 0; i < remain; i++)
//{
//    Console.Write(remainSeats.Dequeue() + " ");
//}

//bool SplittingaStringIntoDescendingConsecutiveValues(string s)
//{
//    List<string> res = new List<string>();
//    var result = BackTracking(s, 0, res);
//    return result;
//}

//bool BackTracking(string s, int start, List<string> res)
//{
//    if (string.Join("", res) == s && res.Count > 1)
//    {
//        return true;
//    }
//    for (int end = start; end < s.Length; end++)
//    {
//        string str = s.Substring(start, end - start + 1);
//        int number = int.Parse(str);
//        int last = res.Count > 0 ? int.Parse(res.ElementAt(res.Count - 1)) : int.MaxValue;

//        if ((number == last - 1) || res.Count == 0)
//        {
//            res.Add(str);
//            var result = BackTracking(s, end + 1, res);
//            if (result) return true;
//            res.RemoveAt(res.Count - 1);
//        }
//    }
//    return false;
//}

//var res = SplittingaStringIntoDescendingConsecutiveValues("9080701");

//Console.WriteLine("the result is: " + res);

//List<int> PlusOne(List<int> nums)
//{
//    int carry = 1;
//    int i = nums.Count - 1;

//    while(carry == 1)
//    {

//        int cNum = nums[i];
//        if (cNum == 9)
//        {
//            nums[i] = 0;
//        }
//        else
//        {
//            nums[i] = cNum + 1;
//            carry = 0;
//        }

//        if (carry == 0) break;
//        if(i == 0)
//        {
//            nums.Insert(0, 1);
//            carry = 0;
//        }
//        i--;
//    }

//    return nums;
//}

//var res = PlusOne(new List<int>()
//{
//    9, 9, 9
//});


//PrintListArray4(res);

//List<int> MinimumIntervaltoIncludeEachQuery(List<List<int>> intervals, List<int> queries)
//{
//    Dictionary<int, List<int>> map = new Dictionary<int, List<int>>();
//    Dictionary<int, int> res = new Dictionary<int, int>();
//    PriorityQueue<(int, int), (int, int)> minHeap = new PriorityQueue<(int, int), (int, int)>();
//    int j = 0;

//    for (int i = 0; i < queries.Count; i++)
//    {
//        if (!map.ContainsKey(queries[i])) map[queries[i]] = new List<int>();
//        map[queries[i]].Add(i);
//    }
//    intervals.Sort((a, b) =>
//    {
//        int cmp = a[1].CompareTo(b[1]);
//        if (cmp != 0) return cmp;

//        return (a[0] + a[1]).CompareTo(b[0] + b[1]);
//    });

//    foreach (var q in queries)
//    {
//        while (j < intervals.Count && intervals[j][0] <= q)
//        {
//            int l = intervals[j][0], r = intervals[j][1];
//            minHeap.Enqueue((r - l + 1, r), (r - l + 1, r));
//            j++;
//        }
//        var min = minHeap.Peek();
//        while (minHeap.Count > 0 && min.Item2 < q)
//        {
//            minHeap.Dequeue();
//            min = minHeap.Peek();
//        }
//        min = minHeap.Peek();
//        res[q] = minHeap.Count > 0 ? min.Item1 : -1;
//    }


//    int[] ints = new int[queries.Count];

//    for (int i = 0; i < queries.Count; i++)
//    {
//        ints[i] = res[queries[i]];
//    }

//    return ints.ToList();
//}

//List<List<int>> data = new List<List<int>> {
//   new() {2, 3},
//    new() {2, 5},
//    new() {1, 8},
//    new() {20, 25}
//};
//List<int> queires = new List<int>() { 2, 19, 5, 22 };

//var res = MinimumIntervaltoIncludeEachQuery(data, queires);

//PrintListArray4(res);


//PriorityQueue<(int, int), (int, int)> minHeap = new PriorityQueue<(int, int), (int, int)>();

//minHeap.Enqueue((1, 4), (1, 4));
//minHeap.Enqueue((1, 3), (1, 3));
//minHeap.Enqueue((1, 2), (1, 2));

//Console.WriteLine();

//int PerfectSquares(int n)
//{
//    int[] dp = new int[n + 1];
//    Array.Fill(dp, n + 1);
//    dp[0] = 0;

//    for(int i = 1; i <= n; i++)
//    {
//        for (int j = 1; j * j <= i; j++) {
//            int square = j * j;
//            dp[i] = Math.Min(dp[i], dp[i - square] + 1);
//        }
//    }
//    return dp[n];
//}

//var res = PerfectSquares(12);

//Console.WriteLine(res);

//int FirstMissingPositive(List<int> nums)
//{
//    for (int i = 0; i < nums.Count; i++)
//    {
//        while (nums[i] > 0 && nums[i] < nums.Count && nums[nums[i] - 1] != nums[i])
//        {
//            int temp = nums[i];
//            nums[i] = nums[temp - 1];
//            nums[temp - 1] = temp;
//        }
//    }

//    for (int i = 0; i < nums.Count; ++i)
//    {
//        if (nums[i] != i + 1)
//        {
//            return i;
//        }
//    }
//    return nums.Count + 1;
//}

//int EditDistance(string word1, string word2)
//{
//    int length1 = word1.Length + 1;
//    int length2 = word2.Length + 1;
//    int[,] dp = new int[length1, length2];
//    for (int i = 0; i < length1; i++)
//    {
//        dp[i, 0] = i;
//    }
//    for (int i = 0; i < length2; i++)
//    {
//        dp[0, i] = i;
//    }

//    for (int i = 0; i < word1.Length; i++)
//    {
//        for (int j = 0; j < word2.Length; j++)
//        {
//            if (word1[i] == word2[j])
//            {
//                dp[i + 1, j + 1] = dp[i, j];
//            }
//            else
//            {
//                dp[i + 1, j + 1] = Math.Min(Math.Min(dp[i, j + 1], dp[i + 1, j]), dp[i, j]) + 1;
//            }
//        }
//    }
//    int actionD = 0;
//    int actionI = 0;
//    int actionR = 0;

//    int w1 = word1.Length;
//    int w2 = word2.Length;
//    while (w1 >0 || w2 > 0)
//    {
//        if (word1[w1 - 1] !=  word2[w2 - 1])
//        {
//            if (dp[w1 - 1, w2] + 1 == dp[w1, w2])
//            {
//                actionD++;
//                w1--;
//            }
//            else if(dp[w1, w2 - 1] + 1 == dp[w1, w2])
//            {
//                actionI++;
//                w2--;
//            }else if (dp[w1 - 1, w2 - 1] + 1 == dp[w1, w2])
//            {
//                actionR++;
//                w1--;
//                w2--;
//            }
//        }
//        else
//        {
//            w1--;
//            w2--;
//        }

//    }

//    return actionD + actionI + actionR;
//}

//var res = EditDistance("horse", "ros");

//Console.WriteLine(res);

//int MaxSumMinProduct(int[] nums)
//{
//    int[] prefix = new int[nums.Length + 1];
//    int n = nums.Length;

//    for(int i = 0; i < nums.Length; i++)
//    {
//        prefix[i + 1] = prefix[i] + nums[i];
//    }

//    int[] left = new int[n];
//    int[] right = new int[n];
//    Stack<int> stack = new Stack<int>();

//    for(int i = 0; i < n; i++)
//    {
//        while(stack.Count > 0 && nums[stack.Peek()] >= nums[i])
//        {
//            stack.Pop();
//        }

//        left[i] = stack.Count == 0 ? -1 : stack.Peek();
//        stack.Push(i);
//    }

//    stack.Clear();

//    for (int i = n - 1; i >= 0; i--) { 
//        while(stack.Count > 0 && nums[stack.Peek()] >= nums[i])
//        {
//            stack.Pop();
//        }

//        right[i] = stack.Count == 0 ? n : stack.Peek();
//        stack.Push(i);
//    }
//    int res = 0;

//    for(int i = 0; i< n; i++)
//    {
//        int l = left[i] + 1;
//        int r = right[i] - 1;

//        int total = prefix[r + 1] - prefix[l];
//        res = Math.Max(res, total * nums[i]);
//    }

//    return res % 1000000007;
//}
//MaxSumMinProduct(new int[] { 2, 3, 3, 1, 2 });


//int DistinctSubsequences(string source, string target)
//{
//    int s = source.Length + 1;
//    int t = target.Length + 1;
//    int[,] dp = new int[s, t ];

//    for (int i = 0; i < t; i++)
//    {
//        dp[0, i] = 0;
//    }
//    for (int i = 0; i < s; i++)
//    {
//        dp[i, 0] = 1;
//    }

//    for (int j = 0; j < source.Length; j++) {
//        for (int i = 0; i < target.Length; i++) {
//            if (source[j] == target[i])
//            {
//                dp[j + 1, i + 1] = dp[j, i] + dp[j, i + 1];
//            }
//            else
//            {
//                dp[j + 1, i + 1] = dp[j, i + 1];
//            }
//        }
//    }
//    PrintMatrix(dp);

//    return dp[s - 1, t - 1];
//}

//var res = DistinctSubsequences("rabbbit", "rabbit");
//Console.WriteLine(res);

//int BestTimetoBuyandSellaStockII(int[] nums)
//{
//    int total = 0;
//    int min = 0;
//    int max = 0;
//    Stack<int> stack = new Stack<int>();

//    for(int i = 0; i < nums.Count(); i++)
//    {
//        int cNum = nums[i];

//        if(stack.Count == 0)
//        {
//            stack.Push(cNum);
//            min = cNum;
//            max = cNum;
//        }else if(cNum > stack.Peek())
//        {
//            stack.Push(cNum);
//            max = cNum;
//        }
//        else if(cNum < stack.Peek())
//        {
//            if (max > min) total += max - min;
//            while (stack.Count > 0) {
//                stack.Pop();
//            }
//            stack.Push(cNum);
//            min = cNum;
//            max = cNum;
//        }
//    }
//    if(stack.Count > 0)
//    {
//        total = max - min;
//    }

//    return total;
//}

////var res = BestTimetoBuyandSellaStockII(new int[] { 7, 1, 5, 3, 6, 4 });
//var res = BestTimetoBuyandSellaStockII(new int[] { 1, 2, 3, 4, 5, 6, 6, 8 });

//Console.WriteLine(res);

//int CombinationSumIV(int[] nums, int target)
//{
//    int[] dp = new int[target + 1];
//    Array.Fill(dp, target + 1);
//    List<int> check = new List<int>();
//    return dfs(nums, dp, 0, target);
//}

//int dfs(int[] nums, int[] dp, int num, int target)
//{
//    int way = 0;
//    if (num > target) return 0;
//    if (num == target)
//    {
//        return 1;
//    }

//    if (dp[num] != target + 1) return dp[num];

//    for (int i = 0; i < nums.Length; i++)
//    {
//        int nextNum = num + nums[i];
//        way += dfs(nums, dp, nextNum, target);
//    }

//    return way;
//}

//int[] nums = new int[] { 3, 4, 5, 6, 7, 8, 9, 10 };

//var res = CombinationSumIV(nums, 10);

//Console.WriteLine(res);

//int MaxCoins(int[] nums)
//{
//    int n = nums.Length;
//    int[] padded = new int[n + 2];
//    padded[0] = 1;
//    padded[n + 1] = 1;
//    for (int i = 0; i < n; i++)
//    {
//        padded[i + 1] = nums[i];
//    }

//    // Memoization dictionary
//    Dictionary<(int, int), int> memo = new Dictionary<(int, int), int>();

//    int Burst(int left, int right)
//    {
//        if (right - left == 1)
//            return 0;

//        if (memo.ContainsKey((left, right)))
//            return memo[(left, right)];

//        int maxCoins = 0;
//        for (int i = left + 1; i < right; i++)
//        {
//            int coins = padded[left] * padded[i] * padded[right];
//            coins += Burst(left, i) + Burst(i, right);
//            maxCoins = Math.Max(maxCoins, coins);
//        }

//        memo[(left, right)] = maxCoins;
//        return maxCoins;
//    }

//    return Burst(0, n + 1);
//}

//int[] nums = { 4, 5, 3, 7, 8, 9, 6 };
//Console.WriteLine(MaxCoins(nums));

//List<int> TopKFrequentElements(List<int> nums, int k)
//{
//    List<int> ints = new List<int>();
//    Dictionary<int, int> map = new Dictionary<int, int>();
//    List<List<int>> bucket = new List<List<int>>();
//    for(int i = 0; i < nums.Count; i++)
//    {
//        bucket.Add(new List<int>());
//    }

//    for (int i = 0; i < nums.Count; i++)
//    {
//        int cNum = nums[i];
//        if (!map.ContainsKey(cNum)) map[cNum] = 0;
//        map[cNum]++;
//    }

//    foreach (var item in map.Keys)
//    {
//        bucket[map[item]].Add(item);
//    }

//    int count = 0;
//    for (int i = bucket.Count - 1; i >= 0; i--)
//    {
//        for (int j = 0; j < bucket[i].Count; j++)
//        {
//            if (count == k) return ints;
//            ints.Add(bucket[i][j]);
//            count++;
//        }
//    }

//    return ints;
//}

//var data = new List<int>() { 1, 1, 1, 2, 2, 3 };

//var res = TopKFrequentElements(data, 2);

//PrintListArray4(res); 


//int KokoEatingBananas(List<int> nums, int h)
//{
//    int left = 1, right = nums.Max();
//    int mid = (left + right) / 2;
//    List<int> eating = new List<int>();

//    while(left <= right)
//    {
//        eating.Clear();
//        mid = (left + right) / 2;

//        for (int i = 0; i < nums.Count; i++)
//        {
//            int eatTime = (int) Math.Ceiling((decimal)nums[i] / mid);
//            eating.Add(eatTime);
//        }

//        int total = eating.Sum();
//        if (total > h) left = mid + 1;
//        else right = mid - 1;
//    }

//    return mid;
//}

//List<int> nums = new List<int>() { 3, 6, 7, 11 };

//var res = KokoEatingBananas(nums, 8);

//Console.WriteLine(res);

//int[] GetHashes(string input, int m, int k)
//{
//    int[] hashes = new int[k];

//    // Get bytes of the input string
//    byte[] bytes = Encoding.UTF8.GetBytes(input);

//    // Use SHA256 and MD5 as two base hash functions
//    int h1 = GetIntHash(SHA256.HashData(bytes)) % m;
//    int h2 = GetIntHash(MD5.HashData(bytes)) % m;

//    // Ensure h2 is not zero to avoid duplicates
//    if (h2 == 0) h2 = 1;

//    // Generate k hash values using double hashing
//    for (int i = 0; i < k; i++)
//    {
//        hashes[i] = (h1 + i * h2) % m;
//    }

//    return hashes;
//}

//int GetIntHash(byte[] hashBytes)
//{
//    // Convert first 4 bytes to int (Big-endian or little-endian as needed)
//    return BitConverter.ToInt32(hashBytes, 0) & 0x7FFFFFFF; // Keep it positive
//}

//var res = GetHashes("Va Toi Cung Yeu Em", 100000, 4);

//PrintList(res);

//int NumberofWaystoRearrangeSticksWithKSticksVisible(int n, int k)
//{
//    int res = 0;
//    Dictionary<(int, int), int> dp = new Dictionary<(int, int), int>();

//    res = dfs(n, k, dp);

//    return res % (1000000000 + 7);
//}

//int dfs(int n, int k, Dictionary<(int, int), int> dp)
//{
//    int res = 0;
//    if (n == k) return 1;
//    if (n == 0 || k == 0) return 0;
//    if (dp.ContainsKey((n, k))) return dp[(n, k)];

//    res = dfs(n -1, k - 1, dp) + (dfs(n - 1, k, dp) * (n - 1));

//    return res % (1000000000 + 7);
//}

//var res = NumberofWaystoRearrangeSticksWithKSticksVisible(4, 2);
//Console.WriteLine(res);

//List<int> RedundantConnection(List<List<int>> edges)
//{
//    List<int> res = new List<int>();
//    HashSet<int> set = new HashSet<int>();
//    var firstEdge = edges[0];
//    set.Add(firstEdge[0]);
//    set.Add(firstEdge[1]);

//    for(int i = 1; i <  edges.Count; i++)
//    {
//        var cEdge = edges[i];
//        if (set.Contains(cEdge[0]) && set.Contains(cEdge[1])) {
//            res = cEdge;
//            break;
//        }
//        else if (set.Contains(cEdge[0]))
//        {
//            set.Add(cEdge[1]);
//        }
//        else
//        {
//            set.Add(cEdge[0]);
//        }
//    }

//    return res;
//}

//List<List<int>> edges = new List<List<int>>()
//{
//    new List<int> {1, 2},
//    new List<int> {2, 3},
//    new List < int > { 3, 4 },
//    new List < int > { 4, 5 },
//    new List < int > { 5, 1 }
//};

////List<List<int>> edges = new List<List<int>>()
////{
////    new List<int> { 1, 2 },
////    new List<int> { 2, 3 },
////    new List<int>{ 3, 4 },
////    new List<int> {1, 4 },
////    new List<int> {1, 5 }
////};

//var res = RedundantConnection(edges);

//PrintListArray4(res);

//string SerializeAndDeserializeTree(TreeNode node)
//{
//    List<string> res = new List<string>();

//    SerializeTree(node, res);
//    TreeNode head = new TreeNode();
//    var tree = DeserializeTree(head, res);
//    Console.WriteLine(string.Join(",", res));
//    res.Clear();
//    SerializeTree(node, res);

//    return string.Join(",", res);
//}

//void SerializeTree(TreeNode? node, List<string> res)
//{
//    if(node == null) { 
//        res.Add("#");
//        return;
//    }

//    res.Add(node.Value.ToString());

//    SerializeTree(node.Left, res);
//    SerializeTree(node.Right, res);
//}
//int cIndex = 0;
//TreeNode? DeserializeTree(TreeNode? node, List<string> data)
//{
//    if (cIndex >= data.Count)
//    {
//        return null;
//    }
//    node.Value =  int.Parse(data[cIndex]);

//    if (cIndex + 1 < data.Count && data[cIndex + 1].ToString() == "#")
//        return null;
//    else
//    {
//        TreeNode leftNode = new TreeNode();
//        cIndex++;
//        node.Left = DeserializeTree(leftNode, data);
//    }
//    if (cIndex + 1 < data.Count && data[cIndex + 1].ToString() == "#")
//        return null;
//    else
//    {
//        TreeNode rightNode = new TreeNode();
//        cIndex++;
//        node.Left = DeserializeTree(rightNode, data);
//    }
//    return node;
//}

//var res = SerializeAndDeserializeTree(treeNode4);
//Console.WriteLine(res);

//int PartitionEqualSubsetSum(List<int> nums)
//{
//    int sum = nums.Sum();
//    if (sum % 2 != 0) return -1;
//    int mid = sum / 2;
//    HashSet<int> set = new HashSet<int>();
//    set.Add(0);

//    for(int i = 0; i < nums.Count; i++)
//    {
//        HashSet<int> temp = new HashSet<int>();
//        foreach (var item in set)
//        {
//            int nextNum = nums[i] + item;
//            if (nextNum == mid) return mid;
//            if(nextNum < mid)
//                temp.Add(nextNum);
//            temp.Add(item);
//        }
//        set = temp;
//    }
//    return -1;
//}

//List<int> nums = new List<int> { 5, 7, 11, 12, 3 };

//var res = PartitionEqualSubsetSum(nums);

//Console.WriteLine(res);

//bool WordBreak(string text, List<string> words)
//{
//    HashSet<int> windows = new HashSet<int>();
//    HashSet<string> set = new HashSet<string>();

//    foreach (string word in words)
//    {
//        set.Add(word);
//        windows.Add(word.Length);
//    }
//    int currentPoint = 0;

//    while (currentPoint < text.Length)
//    {
//        int tryFail = 0;
//        foreach (int word in windows) {
//            string sub = "";
//            if (currentPoint + word <= text.Length)
//            {
//                sub = text.Substring(currentPoint, word);
//            }
//            if (!set.Contains(sub)) tryFail += 1;
//            else
//            {
//                currentPoint += word;
//                break;
//            }
//            if (tryFail == windows.Count) return false;
//        }
//    }
//    if (currentPoint == text.Length) return true;
//    else return false;
//}

//var res = WordBreak("catsandog", new List<string> { "cats", "dog", "sand", "and", "cat" });

//Console.WriteLine(res);

//bool HandofStraights(List<int> nums, int size)
//{
//    List<List<int>> res = new List<List<int>>();
//    if (nums.Count > 0 && size == 0) return false;
//    if (nums.Count % size != 0) return false;
//    Dictionary<int, int> map = new Dictionary<int, int>();
//    int min = int.MaxValue;

//    for(int i = 0; i < nums.Count; i++)
//    {
//        if (!map.ContainsKey(nums[i]))
//        {
//            map[nums[i]] = 0;
//        }
//        map[nums[i]]++;
//    }

//    while(map.Count > 0)
//    {
//        min = int.MaxValue;
//        List<int> ints = new List<int>();

//        foreach (var item in map.Keys)
//        {
//            if (item < min) min = item;
//        }

//        for (int i = 0; i < size; i++)
//        {
//            if (map.ContainsKey(min))
//            {
//                ints.Add(map[min]);
//                map[min]--;
//                if (map[min] == 0) map.Remove(min);
//                min++;
//                continue;
//            }
//            else
//            {
//                return false;
//            }
//        }

//        res.Add(ints);
//    }

//    return res.Count == size ? true: false;
//}

//var res = HandofStraights(new List<int>() { 1, 2, 3, 4 }, 2);

//Console.WriteLine(res);

//bool MeetingRooms(List<Tuple<int, int>> meetings)
//{
//    meetings.Sort((a, b) => a.Item1.CompareTo(b.Item2));

//    for(int i = 0; i  < meetings.Count - 1; i++)
//    {
//        var cMeeting = meetings[i];
//        var nMeeting = meetings[i + 1];

//        if (cMeeting.Item2 > nMeeting.Item1) return false;
//    }
//    return true;
//}

//var meetings = new List<Tuple<int, int>>()
//{
//    new Tuple<int, int>(0, 5),
//    new Tuple<int, int>(5, 10),
//    new Tuple<int, int>(15, 20)
//};

//var res = MeetingRooms(meetings);

//Console.WriteLine(res);

//bool JumpGameVII(string s, int min, int max)
//{
//    Queue<int> positions = new Queue<int>();
//    positions.Enqueue(0);
//    int sLen = s.Length;
//    if (s[0] != '0' || s[sLen - 1] != '0') return false;
//    int farthest = 0;

//    while (positions.Count > 0)
//    {
//        var pos = positions.Dequeue();
//        int posMin = Math.Max(pos + min, farthest + 1);
//        int posMax = pos + max;
//        if (posMin < sLen)
//        {
//            for (int j = posMin; j <= posMax && j < sLen; j++)
//            {
//                if (s[j] == '0')
//                {
//                    if (j == sLen - 1) return true;
//                    positions.Enqueue(j);
//                }
//            }
//        }
//        farthest = posMax;
//    }
//    return false;
//}

//var res = JumpGameVII("01101110", 2, 3);
//Console.WriteLine(res);

//int MeetingRoomsII(List<Tuple<int, int>> meetings)
//{
//    meetings.Sort((a, b) => a.Item1.CompareTo(b.Item1));
//    List<List<Tuple<int, int>>> rooms = new List<List<Tuple<int, int>>>();
//    rooms.Add( new List<Tuple<int, int>>());
//    PriorityQueue<int, (int, int)> priorityQueue = new PriorityQueue<int, (int, int)>();

//    for (int i = 0; i < meetings.Count; i++)
//    {
//        var meeting = meetings[i];
//        int currentRoom = rooms.Count;
//        if (rooms[currentRoom - 1].Count == 0)
//        {
//            rooms[currentRoom - 1].Add(meeting);
//            priorityQueue.Enqueue(meeting.Item2, (meeting.Item2, currentRoom - 1));
//        }
//        else
//        {
//            int endCurrent = rooms[currentRoom - 1][rooms[currentRoom - 1].Count - 1].Item2;
//            if(endCurrent <= meeting.Item1)
//            {
//                rooms[currentRoom - 1].Add(meeting);
//                priorityQueue.Enqueue(meeting.Item2, (meeting.Item2, currentRoom - 1));
//            }
//            else
//            {
//                if(priorityQueue.Peek() <= meeting.Item1)
//                {
//                    int available = priorityQueue.Dequeue();
//                    rooms[available].Add(meeting);
//                    priorityQueue.Enqueue(meeting.Item2, (meeting.Item2, available));
//                }
//                else
//                {
//                    rooms.Add(new List<Tuple<int, int>>());
//                    rooms[rooms.Count - 1].Add(meeting);
//                    priorityQueue.Enqueue(meeting.Item2, (meeting.Item2, rooms.Count - 1));
//                }
//            }
//        }
//    }
//    return rooms.Count();
//}

//List<Tuple<int, int>> meetings = new List<Tuple<int, int>>()
//{
//    new Tuple<int, int>(1,2),
//    new Tuple<int, int>(2,3)
//};

//var res = MeetingRoomsII(meetings);
//Console.WriteLine(res);

//int LowestCommonAncestor(TreeNode node, int p, int q)
//{
//    if (p > q)
//    {
//        (q, p) = (p, q);
//    }

//    return dfs(node, p, q);
//}

//int dfs(TreeNode node, int p, int q)
//{
//    if (p < node.Value && node.Value < q)
//    {
//        return node.Value.Value;
//    }
//    else if (node.Value == p && (node.Left?.Value == q || node.Right?.Value == q))
//    {
//        return p;
//    }
//    else if (node.Value == q && (node.Left?.Value == p || node.Right?.Value == p))
//    {
//        return q;
//    }
//    else
//    {
//        if(q < node.Value)
//        {
//            return dfs(node.Left, p, q);
//        }
//        else
//        {
//            return dfs(node.Right, p, q);
//        }
//    }
//}

//var res = LowestCommonAncestor(treeNode4, 6, 9);
//Console.WriteLine(res);

//List<int> ProductofArrayExceptSelf(List<int> nums)
//{
//    List<int> res = new List<int>();

//    int pre = 1;
//    for(int i = 0; i < nums.Count; i++)
//    {
//        res.Add(pre);
//        pre *= nums[i];
//    }
//    int post = 1;
//    for(int i = nums.Count - 1; i >= 0; i--)
//    {
//        res[i] *= post;
//        post *= nums[i];
//    }

//    return res;
//}

//var res = ProductofArrayExceptSelf(new List<int>() { 1, 2, 3, 4 });

//PrintListArray4(res);   

//int LongestRepeatingCharacterReplacement(string s, int k)
//{
//    Dictionary<char, int> chars = new Dictionary<char, int>();
//    int longest = 1;
//    int left = 0;
//    int maxFrequence = 0;
//    for(int right = 0; right < s.Length; right++)
//    {
//        char cRight = s[right];
//        if (!chars.ContainsKey(cRight)) chars[cRight] = 0;
//        chars[cRight] += 1;
//        if(chars[cRight] > maxFrequence) maxFrequence = chars[cRight];

//        while(right - left + 1 - maxFrequence > k)
//        {
//            char cLeft = s[left];
//            chars[cLeft]--;
//            left++;
//            maxFrequence = 0;
//            foreach (var item in chars.Keys)
//            {
//                if (chars[item] > maxFrequence) { maxFrequence = chars[item]; }
//            }
//        }
//        if(right - left + 1 > longest) longest = right - left + 1;
//    }

//    return longest;
//}

////var res = LongestRepeatingCharacterReplacement("AABABBA", 1);
//var res = LongestRepeatingCharacterReplacement("AABBBBAABBBABB", 3);

//Console.WriteLine(res);

//bool GraphValidTree(int[][] edges, int nodes)
//{
//    if (nodes == 0) return true;

//    Dictionary<int, List<int>> adj = new Dictionary<int, List<int>>();

//    foreach (var edge in edges)
//    {
//        if (!adj.ContainsKey(edge[0]))
//        {
//            adj[edge[0]] = new List<int>();
//        }
//        adj[edge[0]].Add(edge[1]);
//        if (!adj.ContainsKey(edge[1]))
//        {
//            adj[edge[1]] = new List<int>();
//        }
//        adj[edge[1]].Add(edge[0]);
//    }

//    HashSet<int> visited = new HashSet<int>();

//    bool DFS(int current, int prev)
//    {
//        if (visited.Contains(current)) return false;

//        foreach (var item in adj[current])
//        {
//            if (item == prev) continue;

//            var res = DFS(item, current);
//            if (!res) return false;
//        }
//        return true;
//    }

//    return DFS(0, -1) && nodes == visited.Count;
//}

//int[][] edges = new int[4][]
//{
//    new int[]{0, 1 },
//    new int[]{0, 2 },
//    new int[]{0, 3 },
//    new int[]{1, 4 }
//};

//var res = GraphValidTree(edges, 4);
//Console.WriteLine(res);

//List<(int, int)> PacificAtlanticWaterFlow(List<List<int>> heights)
//{
//    HashSet<(int, int)> pacific = new HashSet<(int, int)>();
//    HashSet<(int, int)> atlantic = new HashSet<(int, int)>();
//    int row = heights.Count;
//    int col = heights[0].Count;

//    List<List<int>> directions = new List<List<int>>() {
//        new List<int> { 1, 0 },
//        new List<int> { 0, 1 },
//        new List<int> { -1, 0 },
//        new List<int> { 0, -1 }
//    };

//    void DFS((int, int) cPos, HashSet<(int, int)> ocean, int prev)
//    {
//        if (cPos.Item1 == row || cPos.Item2 == col || cPos.Item1 < 0 || cPos.Item2 < 0 
//                || ocean.Contains((cPos.Item1, cPos.Item2)) 
//                || heights[cPos.Item1][cPos.Item2] < prev) return;
//        ocean.Add((cPos.Item1, cPos.Item2));

//        foreach (var item in directions)
//        {
//            int nextRow = cPos.Item1 + item[0];
//            int nextCol = cPos.Item2 + item[1];

//            DFS((nextRow, nextCol), ocean, heights[cPos.Item1][cPos.Item2]);            
//        }
//    }

//    for(int i = 0; i < col; i++)
//    {
//        DFS((0, i), pacific, -1);
//        DFS((row - 1, i), atlantic, -1);
//    }

//    for(int i = 0; i < row; i++)
//    {
//        DFS((i, 0), pacific, -1);
//        DFS((i, col - 1), atlantic, -1);
//    }

//    return pacific.Intersect(atlantic).ToList();
//}

//List<List<int>> heights = new List<List<int>>()
//{
//    new List<int>(){ 1, 2, 2, 3, 5 },
//    new List<int>(){ 3,2,3,4,4 },
//    new List<int>(){ 2,4,5,3,1 },
//    new List<int>(){ 6,7,1,4,5 },
//    new List<int>(){ 5,1,1,2,4 }
//};

//var res = PacificAtlanticWaterFlow(heights);

//PrintListArray6(res);

//int PalindromicSubstrings(string s)
//{
//    int res = 0;
//    for (int i = 0; i < s.Length; i++)
//    {
//        int left = i, right = i;
//        checkPalindrome(left, right);

//        right = i + 1;
//        checkPalindrome(left, right);
//    }
//    void checkPalindrome(int left, int right)
//    {
//        while (left >= 0 && right < s.Length)
//        {
//            if (s[left] == s[right])
//            {
//                res++;
//                left--;
//                right++;
//                continue;
//            }
//            break;
//        }
//    }
//    return res;
//}

//int res = PalindromicSubstrings("abc");

//Console.WriteLine(res);

//List<int> ProcessTasksUsingServers(List<int> servers, List<int> tasks)
//{
//    PriorityQueue<(int weight, int index), (int weight, int index)> available = new PriorityQueue<(int weight, int index), (int weight, int index)>();
//    PriorityQueue<(int endTime, int weight, int index), (int endTime, int weight, int index)> busy = new PriorityQueue<(int endTime, int weight, int index), (int endTime, int weight, int index)>();
//    List<int> res = new List<int>();

//    for(int i = 0; i < servers.Count; i++)
//    {
//        available.Enqueue((servers[i], i), (servers[i], i));
//    }

//    int t = 0;
//    for(int i = 0; i < tasks.Count; i++)
//    {
//        while(busy.Count > 0 && busy.Peek().endTime <= t)
//        {
//            var aval = busy.Dequeue();
//            available.Enqueue((aval.weight, aval.index), (aval.weight, aval.index));
//        }

//        if(available.Count > 0)
//        {
//            var avail = available.Dequeue();
//            busy.Enqueue((t + tasks[i], avail.weight, avail.index), (t + tasks[i], avail.weight, avail.index));
//            res.Add(avail.index);
//        }

//        t++;
//    }

//    return res;
//}

//List<int> servers = new List<int>()
//{
//    3,3,2
//};

//List<int> tasks = new List<int>()
//{
//    1,2,3,2,1,2
//};

//var res = ProcessTasksUsingServers(servers, tasks);

//PrintListArray4(res);

//List<int> MergeSortedArray(List<int> nums1, List<int> nums2, int m, int n)
//{
//    int maxIndex2 = n - 1;
//    int maxIndex1 = nums1.Count - m - 1;
//    for(int i = nums1.Count - 1; i >= 0; i--)
//    {
//        if (maxIndex2 >= 0 && nums2[maxIndex2] > nums1[maxIndex1])
//        {
//            nums1[i] = nums2[maxIndex2];
//            maxIndex2--;
//        }
//        else
//        {
//            nums1[i] = nums1[maxIndex1];
//            maxIndex1--;
//        }

//    }

//    return nums1;
//}

//List<int> nums1 = new List<int>()
//{
//    1,2,3,0,0,0
//};

//List<int> nums2 = new List<int>()
//{
//    2,5,6
//};

//var res = MergeSortedArray(nums1, nums2, 3, 3);

//PrintListArray4(res);

//NodeChar head = new NodeChar(null);

//void AddWordsDataStructure(string word)
//{
//    if (word.Length == 0) return;
//    if (!head.Next.ContainsKey(word[0]))
//    {
//        NodeChar start = new NodeChar(word[0]);
//        head.Next[word[0]] = start;
//    }
//    NodeChar dummy = head.Next[word[0]];

//    for(int i  = 1; i < word.Length; i++)
//    {
//        if (dummy != null && !dummy.Next.ContainsKey(word[i]))
//        {
//            NodeChar child = new NodeChar(word[i]);
//            dummy.Next[word[i]] = child;
//        }

//        dummy = dummy.Next[word[i]];
//        if(i == word.Length - 1) dummy.isEnd = true;
//    }
//}

//AddWordsDataStructure("hope");
//AddWordsDataStructure("high");
//AddWordsDataStructure("hug");
//AddWordsDataStructure("huge");

//bool SearchWordsDataStructure(string word)
//{
//    List<string> res = new List<string>();
//    Queue<NodeChar> queue = new Queue<NodeChar>();

//    if (word[0] == '.')
//    {
//        foreach (char c in head.Next.Keys) {
//            queue.Enqueue(head.Next[c]);
//        }
//    }
//    else
//    {
//        queue.Enqueue(head.Next[word[0]]);
//    }

//    int level = queue.Count;
//    int i = 1;

//    while (queue.Count > 0) {
//        level--;

//        var current = queue.Dequeue();
//        if (i < word.Length)
//        {
//            if (word[i] == '.')
//            {
//                foreach (char c in current.Next.Keys)
//                {
//                    queue.Enqueue(current.Next[c]);
//                }
//            }
//            else
//            {
//                if (current.Next.ContainsKey(word[i]))
//                    queue.Enqueue(current.Next[word[i]]);
//            }
//        }

//        if (i == word.Length && current.isEnd == true)
//        {
//            return true;
//        }

//        if(level == 0)
//        {
//            i++;
//            level = queue.Count;
//        }
//    }
//    return false;
//}

//var res = SearchWordsDataStructure("hug");

//Console.WriteLine(res);

//List<List<int>> CombinationSum(List<int> nums, int target)
//{
//    var res = new List<List<int>>();
//    BackTracking(nums, 0, target, new List<int>(), res);
//    return res;
//}

//void BackTracking(List<int> nums, int start, int target, List<int> current, List<List<int>> res)
//{
//    int total = current.Sum();
//    if(total == target)
//    {
//        res.Add(current.ToList());
//        return;
//    }
//    if (total > target) return;

//    for (int i = start; i < nums.Count; i++)
//    {
//        current.Add(nums[i]);
//        BackTracking(nums, i, target, current, res);
//        current.RemoveAt(current.Count - 1);
//    }
//    return;
//}

//List<int> candidates = new List<int>()
//{
//    2, 3, 6, 7
//};

//var res = CombinationSum(candidates, 7);

//PrintListArray3(res);

//int BinaryTreeMaximumPathSum(TreeNode treeNode)
//{
//    int maxSum = int.MinValue;

//    int DFS(TreeNode node)
//    {
//        if (node == null) return 0;
//        if(node.Value.Value > maxSum) maxSum = node.Value.Value;

//        int left = Math.Max(DFS(node.Left), 0);
//        int right = Math.Max(DFS(node.Right), 0);
//        if (left > maxSum) maxSum = left;
//        if(right > maxSum) maxSum = right;

//        int total = Math.Max(left + right + node.Value.Value, 0);
//        if(total > maxSum) maxSum = total;

//        return total;
//    }

//    DFS(treeNode);

//    return maxSum;
//}

//var res = BinaryTreeMaximumPathSum(treeNode40);

//Console.WriteLine(res);


//int MinStickers(string[] stickers, string target)
//{
//    int[][] stickerCount = new int[stickers.Length][];
//    for(int i = 0; i < stickers.Length; i++)
//    {
//        stickerCount[i] = new int[26];
//        foreach (var c in stickers[i])
//        {
//            stickerCount[i][c - 'a']++;
//        }
//    }
//    Dictionary<string, int> memo = new Dictionary<string, int>();
//    memo[""] = 0;

//    int DFS(string remain)
//    {
//        if(memo.ContainsKey(remain)) return memo[remain];

//        int[] countRemain = new int[26];
//        foreach (var c in remain)
//        {
//            countRemain[c - 'a']++;
//        }

//        int sticks = int.MaxValue;
//        for (int i = 0; i < stickerCount.Length; i++) {
//            if (stickerCount[i][remain[0] - 'a'] == 0) continue;
//            char[] newChars = new char[remain.Length];
//            int idx = 0;
//            for(int j = 0; j < 26; j++)
//            {
//                int letters = Math.Max( countRemain[j] - stickerCount[i][j], 0);
//                for(int k = 0; k < letters; k++)
//                {
//                    newChars[idx++] = (char)( j + 'a');
//                }
//            }

//            string newWord = new string(newChars, 0, idx);
//            var used = DFS(newWord);
//            if(used != -1)
//            {
//                sticks = Math.Min(sticks, 1 + used);
//            }
//        }
//        memo[remain] = sticks == int.MaxValue ? - 1 : sticks;

//        return memo[remain];
//    }

//    return DFS(target);
//}


//var res = MinStickers(new string[] { "science", "with", "example" }, "thehat");

//Console.WriteLine(res);

//int ClimbingStairs(int target)
//{
//    int one = 1, two = 1;
//    for(int i = 0; i < target; i++)
//    {
//        int temp = one;
//        one = one + two;
//        two = temp;
//    }

//    return one;
//}

//int MinFlips(string s)
//{
//    int n = s.Length;
//    s = s + s;
//    StringBuilder alt1 = new StringBuilder();
//    StringBuilder alt2 = new StringBuilder();
//    for(int i = 0; i < s.Length; i++)
//    {
//        alt1.Append(i % 2 == 0 ? 1 : 0);
//        alt2.Append(i % 2 == 0 ? 0 : 1);
//    }
//    string sAlt1 = alt1.ToString();
//    string sAlt2 = alt2.ToString();
//    int diff1 = 0, diff2 = 0;
//    int l = 0, res = n;

//    for (int r = 0; r < s.Length; r++) {
//        if (s[r] != sAlt1[r]) diff1++;
//        if(s[r] != sAlt2[r]) diff2++;

//        if(r - l + 1 > n)
//        {
//            if (s[l] != sAlt1[l]) diff1--;
//            if (s[l] != sAlt2[l]) diff2--;
//        }
//    }
//    return Math.Min(res, Math.Min(diff1, diff2));
//}

//var res = MinFlips("111000");
//Console.WriteLine(res);

//int[] CountingBits(int n)
//{
//    int[] dp = new int[n];
//    dp[0] = 0;
//    int offset = 2;

//    for(int i = 1; i < n; i++)
//    {
//        if (i == offset) offset *= 2;

//        dp[i] = 1 + dp[offset - i];
//    }
//    return dp;
//}

//var res = CountingBits(10);

//PrintList(res);

//List<string> WordSearchII(char[][] board, List<string> words)
//{
//    int[][] directions = new int[4][]
//    {
//        new int[2]{0, 1 },
//        new int[2]{1, 0 },
//        new int[2]{0, -1 },
//        new int[2]{-1, 0 }
//    };
//    HashSet<string> res = new HashSet<string>();
//    int row = board.Length;
//    int col = board[0].Length;

//    for(int i = 0; i < row; i++)
//    {
//        for(int j = 0; j < col; j++)
//        {
//            for(int k = 0; k < words.Count; k++)
//            {
//                if (board[i][j] == words[k][0]){
//                    DFS(words[k].Substring(1), i, j, k);
//                }
//            }
//        }
//    }

//    void DFS(string word, int r, int c, int i)
//    {
//        if (word.Length == 0)
//        {
//            res.Add(words[i]);   
//            return;
//        }

//        for (int k = 0; k < directions.Length; k++)
//        {
//            int[] direction = directions[k];
//            int newR = direction[0] + r;
//            int newC = direction[1] + c;
//            if (newR < 0 || newC < 0 || newR >= row || newC >= col) continue;
//            if (board[newR][newC] == word[0])
//            {
//                DFS(word.Substring(1), newR, newC, i);
//            }
//        }
//    }

//    return res.ToList();
//}

//char[][] board = new char[][]
//{
//    new char[] { 'g', 'i', 'z' },
//    new char[] { 'u', 'e', 'k' },
//    new char[] { 'q', 's', 'e' }
//};
//List<string> words = new List<string>()
//{
//    "geeks",   // ✅ should be found
//    "quiz",    // ✅ should be found
//    "gee",     // ✅ should be found (partial of "geeks")
//    "ee",      // ✅ should be found (e → e)
//    "see",     // ✅ should be found (s → e → e)
//    "seek",    // ❌ should NOT be found (k is isolated)
//    "ek",      // ✅ should be found
//    "sek",     // ❌ invalid path
//    "zip"      // ❌ doesn't exist
//};

//var res = WordSearchII(board, words);

//PrintListArray5(res);

//int FindComponent(int[][] edges, int n)
//{
//    int[] parent = new int[n];
//    int[] rank = new int[n];
//    int count = n;

//    for (int i = 0; i < n; i++)
//    {
//        parent[i] = i;
//        rank[i] = 1;
//    }

//    int findParent(int i)
//    {
//        if (parent[i] != i)
//        {
//            return findParent(parent[i]);
//        }
//        return parent[i];
//    }

//    void Union(int x, int y)
//    {
//        int pX = findParent(x);
//        int pY = findParent(y);

//        if (pX == pY) return;

//        if (rank[pX] > rank[y])
//        {
//            parent[pY] = pX;
//        }
//        else if (rank[pX] < rank[y])
//        {
//            rank[pX] = pY;
//        }
//        else
//        {
//            parent[pY] = pX;
//            rank[pX]++;
//        }
//        count--;
//    }

//    foreach (var edge in edges) {
//        Union(edge[0], edge[1]);
//    }

//    return count;
//}

//int n = 5; // Number of nodes: 0 to 4
//int[][] edges = new int[3][] {
//    new int[2] { 0, 1 },
//    new int[2] { 1, 2 },
//    new int[2] { 3, 4 }
//};
//var res = FindComponent(edges, n);
//Console.WriteLine(res);

//string AlienDictionary(List<string> words)
//{
//    StringBuilder sb = new StringBuilder();
//    Dictionary<char, List<char>> map = new Dictionary<char, List<char>>();
//    Dictionary<char, int> grade = new Dictionary<char, int>();

//    for (int i = 0; i < words.Count - 1; i++)
//    {
//        string cWord = words[i];
//        string nWord = words[i + 1];
//        if (nWord.StartsWith(cWord)) return "";

//        for (int j = 0; j < cWord.Length; j++) {
//            if (cWord[j] != nWord[j])
//            {
//                char cChar = cWord[j];
//                char nChar = nWord[j];
//                if (!map.ContainsKey(cChar)) map[cChar] = new List<char>();
//                if (!map.ContainsKey(nChar)) map[nChar] = new List<char>();
//                map[cChar].Add(nChar);
//                if (!grade.ContainsKey(cChar)) grade[cChar] = 0;
//                if (!grade.ContainsKey(nChar)) grade[nChar] = 0;
//                grade[nChar]++;
//                break;
//            }
//        }
//    }

//    Queue<char> queue = new Queue<char>();
//    foreach(var item in grade.Keys)
//    {
//        if (grade[item] == 0)
//        {
//            queue.Enqueue(item);
//            grade[item]--;
//        }
//    }

//    while (queue.Count > 0)
//    {
//        char cChar = queue.Dequeue();
//        sb.Append(cChar);
//        foreach(var item in map[cChar])
//        {
//            grade[item]--;
//        }
//        foreach (var item in grade.Keys)
//        {
//            if (grade[item] == 0)
//            {
//                queue.Enqueue(item);
//                grade[item]--;
//            }
//        }
//    }

//    return sb.ToString();
//}

//List<string> words = new List<string>()
//{
//    "wrt", "wrf", "er", "ett", "rftt"
//};

//var res  = AlienDictionary(words);
//Console.WriteLine(res);

//int MaximumDepthofBinaryTree(TreeNode root)
//{
//    if (root == null) return 0;
//    int left = MaximumDepthofBinaryTree(root.Left); 
//    int right = MaximumDepthofBinaryTree(root.Right);
//    return 1 + Math.Max(left, right);
//}

//var res = MaximumDepthofBinaryTree(treeNode4);
//Console.WriteLine(res);

//int MinCostConnectPoints(List<List<int>> points)
//{
//    int totalCost = 0;
//    PriorityQueue<(int cost, int u), int> heap = new PriorityQueue<(int cost, int u), int>();
//    int n = points.Count;
//    int count = 0;
//    heap.Enqueue((0, 0), 0);
//    HashSet<int> visited = new HashSet<int>();

//    while(count < n)
//    {
//        var (cost, u) = heap.Dequeue();
//        if (visited.Contains(u)) continue;

//        visited.Add(u);
//        totalCost += cost;
//        count++;
//        for(int v = 0; v < n; v++)
//        {
//            if (!visited.Contains(v))
//            {
//                int dis = Math.Abs(points[u][0] - points[v][0]) + Math.Abs(points[u][1] - points[v][1]);
//                heap.Enqueue((dis, v), dis);
//            }
//        }
//    }
//    return totalCost;
//}

//List<List<int>> points = new List<List<int>>()
//{
//    new List<int>(){ 0, 0 },
//    new List<int>(){ 2, 2 },
//    new List<int>(){ 3, 10 },
//    new List<int>(){ 5, 2 },
//    new List<int>(){ 7, 0 }
//};

//var res = MinCostConnectPoints(points);
//Console.WriteLine(res);

//bool MergeTripletsFormTargetTriplet(List<List<int>> triplets, List<int> target)
//{
//    List<int> result = new List<int>();

//    for (int i = 0; i < triplets.Count; i++)
//    {
//        var triplet = triplets[i];
//        if (triplet[0] > target[0] || triplet[1] > target[1] || triplet[2] > target[2]) continue;

//        for (int j = 0; j < target.Count; j++)
//        {
//            if (triplet[j] == target[j]) result.Add(triplet[j]);
//        }
//    }

//    return result.Count == target.Count;
//}

//int MaximumNumberRemovableCharacters(string s, string p, List<int> removable)
//{
//    int left = 0,mid = 0, right = removable.Count;
//    while (left <= right)
//    { 
//        mid = (right + left) / 2;
//        if(checkSubsequence(s, p, removable, mid))
//        {
//            left = mid + 1;
//        }
//        else
//        {
//            right = mid - 1;
//        }
//    }
//    return mid;
//}

//bool checkSubsequence(string s, string p, List<int> removable, int k)
//{
//    HashSet<int> remove = new HashSet<int>();
//    for(int v = 0; v < k; v++)
//    {
//        remove.Add(removable[v]);
//    }
//    int i = 0, j = 0;
//    while (i < s.Length && j < p.Length)
//    {
//        if (s[i] == p[j] && !remove.Contains(i))
//        {
//            i++;
//            j++;
//        }
//        else { i++; }
//    }
//    return j == p.Length;
//}

//var res = MaximumNumberRemovableCharacters("abcacb", "ab", new List<int>() { 3, 1, 2, 0, 4 });
//Console.WriteLine(res);

//int FindtheDuplicateNumber(List<int> nums)
//{
//    int slow = nums[0];
//    int fast = nums[0];
//    do
//    {
//        slow = nums[slow];
//        fast = nums[nums[fast]];
//        if (slow == fast) break;
//    } while (slow != fast);

//    slow = nums[0];
//    while (slow != fast) {
//        slow = nums[slow];
//        fast = nums[fast];
//    }

//    return slow;
//}

//int res = FindtheDuplicateNumber(new List<int>() { 5, 1, 2, 3, 4, 5 });

//Console.WriteLine(res);

//List<List<List<char>>> NQueens(int n){
//    if (n == 0) return new List<List<List<char>>>();
//    var result = new List<List<List<char>>>();
//    char[,] board = new char[n, n];

//    List<List<int>> directions = new List<List<int>>()
//    {
//        new List<int>(){ 1, 1 },
//        new List<int>(){ - 1, -1 },
//        new List<int>() { 1, - 1 },
//        new List<int>() { -1, 1 }
//    };

//    void BackTracking(int row)
//    {
//        if(row == n)
//        {
//            List<List<char>> res = new List<List<char>>();
//            for(int i = 0; i < n; i++)
//            {
//                List<char> r = new List<char>();
//                for (int j = 0; j < n; j++)
//                {
//                    if (board[i, j] == 'Q')
//                        r.Add(board[i, j]);
//                    else
//                        r.Add('.');
//                }
//                res.Add(r);
//            }
//            result.Add(res);
//            return;
//        }

//        for(int i = row; i < n; i++)
//        {
//            for(int j = 0; j < n; j++)
//            {
//                if(checkRowCol(i, j) && checkDiagonal(i, j))
//                {
//                    board[i, j] = 'Q';
//                    BackTracking(row + 1);
//                    board[i, j] = '.';
//                }
//            }
//        }
//    }
//    bool checkRowCol(int row, int col)
//    {
//        for (int i = 0; i < n; i++)
//        {
//            if (board[row, i] == 'Q' || board[i, col] == 'Q') return false;
//        }
//        return true;
//    }
//    bool checkDiagonal(int row, int col) {
//        int row1 = row, col1 = col;
//        while(true)
//        {
//            row1 += directions[0][0];
//            col1 += directions[0][1];
//            if (row1 >= n || col1 >= n || row1 < 0 || col1 < 0) break;
//            if (board[row1, col1] == 'Q') return false;
//        }

//        int row2 = row, col2 = col;
//        while (true)
//        {
//            row2 += directions[1][0];
//            col2 += directions[1][1];
//            if(row2 >= n || col2 >= n || row2 < 0 || col2 < 0) break;
//            if (board[row2, col2] == 'Q') return false;
//        }

//        int row3 = row, col3 = col;
//        while (true)
//        {
//            row3 += directions[2][0];
//            col3 += directions[2][1];
//            if(row3 >= n || col3 >= n || row3 < 0 || col3 < 0) break;
//            if (board[row3, col3] == 'Q') return false;
//        }

//        int row4 = row, col4 = col;
//        while (true)
//        {
//            row4 += directions[3][0];
//            col4 += directions[3][1];
//            if(row4 >= n || col4 >= n || row4 < 0 || col4 < 0) break;
//            if (board[row4, col4] == 'Q') return false;
//        }

//        return true;
//    }

//    BackTracking(4);
//    return result;
//}


//var res = NQueens(2);

//PrintListArray7(res);

//int SubarraySumEqualsK(List<int> nums, int k)
//{
//    int left = 0, right = 0, count = 0, res = 0;

//    while(right < nums.Count || count >= k)
//    {
//        if(count > k)
//        {
//            count -= nums[left];
//            left++;
//        }
//        else if(count < k)
//        {
//            count += nums[right];
//            right++;
//        }

//        if(count == k)
//        {
//            res++;
//            count -= nums[left];
//            left++;
//        }
//    }
//    return res;
//}

//var res = SubarraySumEqualsK(new List<int>() { 1, 1, 1 }, 5);
//Console.WriteLine(res);

//int MinimumNumberDaysEatNOranges(int oranges)
//{
//    if (oranges == 1) return 1;
//    if (oranges == 0) return 0;
//    int eat1 = (oranges % 2) + 1 + MinimumNumberDaysEatNOranges(oranges / 2);
//    int eat2 = (oranges % 3) + 1 + MinimumNumberDaysEatNOranges(oranges / 3);
//    return Math.Min(eat1,eat2);
//}

//var res = MinimumNumberDaysEatNOranges(6);

//Console.WriteLine(res);

//bool LinkedListCycle(Node node)
//{
//    var left = node;
//    var right = node;
//    while (left.Next != null && right.Next.Next != null)
//    {
//        left = left.Next;
//        right = right.Next.Next;
//        if(left == right)
//        {
//            return true;
//        }
//    }
//    return false;
//}

//var res = LinkedListCycle(node1);
//Console.WriteLine(res);  


//List<int> DailyTemperatures(List<int> temperatures)
//{
//    int[] result = new int[temperatures.Count];
//    Stack<(int temp, int index)> stack = new Stack<(int temp, int index)>();

//    for(int i = 0; i < temperatures.Count; i++)
//    {
//        int cTemp = temperatures[i];
//        while(stack.Count > 0 && stack.Peek().temp < cTemp)
//        {
//            var cStack = stack.Pop();
//            result[cStack.index] = i - cStack.index;
//        }

//        stack.Push((cTemp, i));
//    }
//    return result.ToList();
//}

//var res = DailyTemperatures(new List<int>() { 60, 50, 40, 30  });
//PrintListArray4(res);

//int CountSubIslands(int[,] grid1, int[,] grid2)
//{
//    int row = grid1.GetLength(0);
//    int col = grid1.GetLength(1);
//    int islands = 0;
//    HashSet<(int, int)> visited = new HashSet<(int, int)>();
//    List<List<int>> directions = new List<List<int>>()
//    {
//        new List<int>(){0, 1 },
//        new List<int>() { 0, - 1 },
//        new List<int>(){ 1, 0 },
//        new List<int>(){ - 1, 0 }
//    };

//    List<(int, int)> land = new List<(int, int)>();
//    for (int i = 0; i < row; i++)
//    {
//        for (int j = 0; j < col; j++)
//        {
//            if(!visited.Contains((i, j)) && grid2[i,j] == 1 && DFS(i, j))
//            {
//                islands++;
//            }
//        }
//    }

//    bool DFS(int r, int c)
//    {
//        bool res = true;
//        if (grid2[r,c] == 1)
//        {
//            visited.Add((r, c));
//            if (grid1[r, c] == 0) res = false;

//            foreach (var dir in directions)
//            {
//                int nR = r + dir[0];
//                int nC = c + dir[1];
//                if(nR < 0 || nC < 0 || nR >= row || nC >= col || visited.Contains((nR, nC))) {  continue; }
//                res &= DFS(nR, nC);
//            }
//        }
//        return res;
//    }

//    return islands;
//}
//int[,] grid1 = new int[,]
//{
//    { 1,1,1,0,0}, {0,1,1,1,1 }, {0,0,0,0,0 }, {1,0,0,0,0 }, {1,1,0,1,1 }
//};
//int[,] grid2 = new int[,]
//{
//    { 1,1,1,0,0}, { 0,0,1,1,1}, { 0,1,0,0,0}, {1,0,1,1,0 }, {0,1,0,1,0 }
//};

//int res = CountSubIslands(grid1 , grid2);
//Console.WriteLine(res);

//int SwimRisingWater(int[,] grid)
//{
//    int time = 0;
//    int len = grid.GetLength(0);
//    PriorityQueue<(int r, int c, int v), int> waiting = new PriorityQueue<(int r, int c, int v), int>();
//    HashSet<(int r, int c)> visited = new HashSet<(int r, int c)>();
//    List<List<int>> directions = new List<List<int>>()
//    {
//        new List<int> { 0, 1 },
//        new List<int> { 0, -1 },
//        new List<int> { 1, 0 },
//        new List<int> { - 1, 0 }
//    };

//    waiting.Enqueue((0, 0, 0), grid[0, 0]);

//    while (waiting.Count > 0)
//    {
//        var next = waiting.Dequeue();
//        time = Math.Max(time, next.v);
//        visited.Add((next.r, next.c));
//        if (next.r == len - 1 && next.c == len - 1)
//        {
//            return time;
//        }
//        foreach (var direction in directions)
//        {
//            int nR = next.r + direction[0];
//            int nC = next.c + direction[1];
//            if (nR < 0 || nC < 0 || nR >= len || nC >= len || visited.Contains((nR, nC))) continue;

//            int v = grid[nR, nC];
//            waiting.Enqueue((nR, nC, v), v);
//        }
//    }
//    return time;
//}

////var res = SwimRisingWater(new int[,]
////{
////    { 0,1,2,3,4},{24,23,22,21,5},{12,13,14,15,16},{11,17,18,19,20},{10,9,8,7,6}
////});

//var res = SwimRisingWater(new int[,]
//{
//    { 0,2 },{ 1,3 }
//});
//Console.WriteLine(res);

//int[,] WallsandGates(int[,] grid)
//{
//    int row = grid.GetLength(0);
//    int col = grid.GetLength(1);
//    Queue<(int r, int c)> queue = new Queue<(int r, int c)>();
//    HashSet<(int r, int c)> visited = new HashSet<(int r, int c)>();
//    List<List<int>> directions = new List<List<int>>()
//    {
//        new List<int>(){ 0, 1 },
//        new List<int>(){ 0, -1 },
//        new List<int>() {1, 0 },
//        new List<int>() {-1, 0 }
//    };

//    for (int i = 0; i < row; i++)
//    {
//        for (int j = 0; j < col; j++)
//        {
//            if (grid[i, j] == 0) queue.Enqueue((i, j));
//        }
//    }

//    while(queue.Count > 0)
//    {
//        var cPos = queue.Dequeue();
//        int cVal = 1 + grid[cPos.r, cPos.c];
//        visited.Add((cPos.r, cPos.c));

//        foreach (var direction in directions)
//        {
//            int nR = cPos.r + direction[0];
//            int nC = cPos.c + direction[1];
//            if (nR < 0 || nC < 0 || nR >= row || nC >= col || visited.Contains((nR, nC)) || grid[nR, nC] == -1) continue;
//            if (grid[nR, nC] > cVal)
//            {
//                grid[nR, nC] = cVal;
//                queue.Enqueue((nR, nC));
//            }
//        }
//    }

//    return grid;
//}

//var res = WallsandGates(new int[,]
//{
//    { int.MaxValue, -1, 0, int.MaxValue },
//    { int.MaxValue, int.MaxValue, int.MaxValue, -1 },
//    { int.MaxValue, -1, int.MaxValue, -1},
//    { 0, -1, int.MaxValue, int.MaxValue },
//});

//PrintMatrix(res);

//int WordLadder(List<string> words, string begin, string target)
//{
//    Dictionary<string, HashSet<string>> map = new Dictionary<string, HashSet<string>>();
//    Queue<string> queue = new Queue<string>();
//    HashSet<string> visited = new HashSet<string>();

//    bool isLadder(string w1, string w2)
//    {
//        int dif = 0;
//        for (int i = 0; i < w1.Length; i++)
//        {
//            if (w1[i] != w2[i]) dif++;
//        }
//        if (dif == 1) return true;
//        return false;
//    }
//    map[begin] = new HashSet<string>();

//    for (int i = 0; i < words.Count; i++)
//    {
//        string word = words[i];
//        if (!map.ContainsKey(word)) map[word] = new HashSet<string>();
//        for (int j = 0; j < words.Count; j++)
//        {
//            string w = words[j];
//            if (word != w && isLadder(w, word))
//            {
//                map[word].Add(w);
//            }
//        }
//    }
//    queue.Enqueue(target);
//    int items = queue.Count;
//    int level = 0;

//    while (queue.Count > 0)
//    {
//        items--;
//        string cWord = queue.Dequeue();
//        if (cWord == begin)
//        {
//            return level + 1;
//        }
//        if (!map.ContainsKey(cWord)) continue;
//        foreach (var word in map[cWord])
//        {
//            if (visited.Contains(word)) continue;
//            queue.Enqueue(word);
//            visited.Add(word);
//        }

//        if (items == 0 && queue.Count > 0)
//        {
//            level++;
//            items = queue.Count;
//        }
//    }

//    return 0;
//}
//var words = new List<string>() { "hot", "dot", "dog", "lot", "log", "cog" };
//var res = WordLadder(words, "hit", "cog");
//Console.WriteLine(res);

//int MaximumAlternatingSubsequenceSum(List<int> nums)
//{
//    int len = nums.Count;
//    Dictionary<(int index, bool even), int> dp = new Dictionary<(int index, bool even), int>();
//    int DFS(int i, bool even)
//    {
//        if (i == len) return 0;

//        if (dp.ContainsKey((i, even))) return dp[(i, even)];

//        int val = even ? nums[i] : -1 * nums[i];

//        dp[(i, even)] = Math.Max(val + DFS(i + 1, !even), DFS(i + 1, even));
//        return dp[(i, even)];
//    }
//    return DFS(0, true);
//}

//var res = MaximumAlternatingSubsequenceSum(new List<int>()
//{
//    9, 9, 4,2,5,3
//});

//Console.WriteLine(res);

//int CountGoodNodesinaBinaryTree(TreeNode root)
//{
//    int DFS(TreeNode node, int max)
//    {
//        if (node == null) return 0;
//        int res = node.Value.Value < max ? 0 : 1;
//        max = Math.Max(node.Value.Value, max);
//        res += DFS(node.Left, max);
//        res += DFS(node.Right, max);
//        return res;
//    }

//    return DFS(root, root.Value.Value);
//}

//Console.WriteLine(CountGoodNodesinaBinaryTree(treeNode4));

//bool VerifyinganAlienDictionary(List<string> words, string order)
//{
//    Dictionary<char, int> map = new Dictionary<char, int>();
//    for(int i = 0; i < order.Length; i++)
//    {
//        map[order[i]] = i;
//    }

//    for(int i = 0; i < words.Count - 1; i++)
//    {
//        string word1 = words[i];
//        string word2 = words[i + 1];
//        if (word1.StartsWith(word2) && word1.Length > word2.Length) return false;
//        else if (word2.StartsWith(word1) && word2.Length > word1.Length) continue;

//        for (int j = 0; j < word1.Length; j++) {
//            char c1 = word1[j];
//            char c2 = word2[j];
//            if (c1 != c2)
//            {
//                if (map[c1] > map[c2])
//                    return false;
//                else
//                    break;
//            }
//        }
//    }
//    return true;
//}

//List<string> words = new List<string>() { "apple", "app" };

//Console.WriteLine(VerifyinganAlienDictionary(words, "abcdefghijklmnopqrstuvwxyz"));

//int MaximumPointsyoucanObtainfromCards(List<int> cardPoints, int k)
//{
//    int n = cardPoints.Count - 1;
//    int DFS(bool side, int l, int r, int remain)
//    {
//        if (remain == 0) return 0;
//        return Math.Max(cardPoints[l] + DFS(side, l + 1, r, remain - 1),
//                cardPoints[r] + DFS(!side, l, r - 1, remain - 1)
//            );
//    }

//    return DFS(true, 0, n, k);
//}

//List<int> cardPoints = new List<int>() { 1, 2, 3, 4, 5, 6, 1 };

//Console.WriteLine(MaximumPointsyoucanObtainfromCards(cardPoints, 3));

//Node LinkedinInterviewQuestion(Node head)
//{
//    Node slow = head;
//    Node fast = head;

//    while(fast != null && fast.Next != null)
//    {
//        slow = slow.Next;
//        fast = fast.Next.Next;
//    }

//    Node prev = null;
//    Node current = slow;

//    while(current != null)
//    {
//        Node temp = current.Next;
//        current.Next = prev;
//        prev = current;
//        current = temp;
//    }
//    slow.Next = null;

//    Node dummy = new Node(0);
//    Node tempFirst = head;
//    Node tempLast = prev;

//    while(tempLast != null)
//    {
//        if(tempFirst != null)
//        {
//            dummy.Next = tempFirst;
//            tempFirst = tempFirst.Next;
//            dummy = dummy.Next;
//        }

//        dummy.Next = tempLast;
//        tempLast = tempLast.Next;
//        dummy = dummy.Next;
//    }

//    return head;
//}

//Node LinkedinInterviewQuestion2(Node head)
//{
//    Node slow = head;
//    Node fast = head;
//    while(fast != null && fast.Next != null)
//    {
//        slow = slow.Next;
//        fast = fast.Next.Next;
//    }

//    Node prev = null;
//    Node current = slow;
//    while(current != null)
//    {
//        Node temp = current.Next;
//        current.Next = prev;
//        prev = current;
//        current = temp;
//    }
//    slow.Next = null;

//    Node first = head;
//    Node second = prev;
//    while (second != null)
//    {
//        Node temp1 = first.Next;
//        Node temp2 = second.Next;

//        first.Next = second;
//        second.Next = temp1; // first.Next

//        first = temp1;
//        second = temp2;
//    }

//    return head;
//}

//var res = LinkedinInterviewQuestion2(node1);

//List<List<int>> KClosestPointstoOrigin(List<List<int>> points, int k)
//{
//    PriorityQueue<List<int>, int> priorityQueue = new PriorityQueue<List<int>, int>();
//    List < List<int> > res = new List<List<int>>();

//    for (int i = 0; i < points.Count; i++)
//    {
//        var point = points[i];
//        int dis = point[0] * point[0] + point[1] * point[1];
//        priorityQueue.Enqueue(point, dis);
//    }

//    while(k > 0)
//    {
//        res.Add(priorityQueue.Dequeue());
//        k--;
//    }
//    return res;
//}

//int PaintHouse(List<List<int>> colors)
//{
//    int row = colors.Count;
//    int col = colors[0].Count;
//    int[,] cost = new int[row + 1, col];
//    cost[0, 0] = 0;
//    cost[0, 1] = 0;
//    cost[0, 2] = 0;
//    for(int i = 0; i < row; i++)
//    {
//        for(int j = 0; j <  col; j++)
//        {
//            int min = int.MaxValue;
//            for(int k = 0; k < col; k++)
//            {
//                if (k == j) continue;
//                min = Math.Min(cost[i, k], min);
//            }
//            cost[i + 1, j] = colors[i][j] + min;
//        }
//    }

//    int res = int.MaxValue;
//    for (int i = 0; i < col; i++) {
//        res = Math.Min(res, cost[row, i]);
//    }
//    return res;
//}
//var colors = new List<List<int>>()
//{
//    new List<int>(){ 17, 2, 17 },
//    new List<int>(){16,16,5 },
//    new List<int>(){14,3,19}
//};

//Console.WriteLine(PaintHouse(colors));

//int EliminateMaximum(int[] dist, int[] speed)
//{
//    int n = dist.Length;
//    int[] timeToReach = new int[n];

//    for (int i = 0; i < n; i++)
//    {
//        // Ceil of dist / speed without using floating point
//        timeToReach[i] = (dist[i] + speed[i] - 1) / speed[i];
//    }

//    Array.Sort(timeToReach);

//    for (int i = 0; i < n; i++)
//    {
//        if (timeToReach[i] <= i)
//            return i;
//    }

//    return n;
//}

//Console.WriteLine(EliminateMaximum(new int[] { 3, 2, 4 }, new int[] { 5, 3, 2 }));

//bool ValidSudoku(int[,] sudoku)
//{
//    int row = 9, col = 9;
//    HashSet<int> set1 = new HashSet<int>();
//    HashSet<int> set2 = new HashSet<int>();
//    Dictionary<(int r, int c), HashSet<int>> squares = new Dictionary<(int r, int c), HashSet<int>>();
//    for (int i = 0; i< row; i++)
//    {
//        for (int j = 0; j < col; j++) {
//            int val1 = sudoku[i, j];
//            if (val1 < 1 && val1 > 9 ||set1.Contains(val1)) return false;
//            else set1.Add(val1);
//            int val2 = sudoku[j, i];
//            if (val2 < 1 && val2 > 9 ||set2.Contains(sudoku[j, i])) return false;
//            else set2.Add(val2);

//            if (!squares.ContainsKey((i / 3, j/3))) squares[(i/3, j / 3)] = new HashSet<int>();
//            if (squares[(i/3, j / 3)].Contains(sudoku[i, j])) return false;
//            squares[(i / 3,j / 3)].Add(sudoku[i, j]);
//        }
//        set1.Clear();
//        set2.Clear();
//    }
//    return true;
//}

//int DecodeWays(string nums)
//{
//    int[] dp = new int[nums.Length + 1];
//    dp[nums.Length] = 1;

//    for (int i = nums.Length - 1; i >= 0; i--)
//    {
//        if (nums[i] == '0') dp[i] = 0;
//        else dp[i] = dp[i + 1];

//        if (i + 1 < nums.Length && nums[i] == '1' || nums[i] == '2' && "0123456".Contains(nums[i + 1]))
//            dp[i] += dp[i + 2];

//    }
//    return dp[0];
//}

//Console.WriteLine(DecodeWays("11116"));

//int TargetSum(List<int> nums, int target)
//{
//    Dictionary<(int i, int t), int> dp = new Dictionary<(int i, int t), int>();
//    int DFS(int i, int total)
//    {
//        if(i == nums.Count)
//        {
//            if (total == target)
//                return 1;
//            else
//                return 0;
//        }
//        if (dp.ContainsKey((i, total))) return dp[(i, total)];

//        dp[(i, total)] = (DFS(i + 1, total + nums[i]) +
//                             DFS(i + 1, total - nums[i]));
//        return dp[(i, total)];
//    }
//    return DFS(0, 0);
//}

//Console.WriteLine(TargetSum(new List<int>() { 1, 1, 1, 1, 1 }, 3));

//int ClimbingStairs(int stairs)
//{
//    int one = 1, two = 1;
//    for(int i = 0; i < stairs - 1; i++)
//    {
//        int temp = two;
//        two = two + one;
//        one = temp;
//    }
//    return two;
//}

//Console.WriteLine(ClimbingStairs(3));

//int MultiplyStrings(string num1, string num2)
//{
//    int result = 0;
//    int iPos = 0, jPos = 0;

//    for (int i = num2.Length - 1; i >= 0; i--)
//    {
//        int cNum2 = num2[i] - '0';
//        for (int j = num1.Length - 1; j >= 0; j--)
//        {
//            int cNum1 = num1[j] - '0';
//            int temp = cNum1 * cNum2;
//            temp *= (int)Math.Pow(10, (iPos + jPos));
//            result += temp;
//            jPos++;
//        }
//        jPos = 0;
//        iPos++;
//    }
//    return result;
//}

//Console.WriteLine(MultiplyStrings("123", "456"));

//uint reverseBits(uint n)
//{
//    uint result = 0;
//    for(int i = 0; i < 32; i++)
//    {
//        result <<= 1;
//        result |= (n & 1);
//        n >>= 1;
//    }
//    return result;
//}

//Console.WriteLine(reverseBits(5));

//int UniqueLength3PalindromicSubsequences(string s)
//{
//    int[] left = new int[26];
//    int[] right = new int[26];
//    char c0 = s[0];
//    left[c0 - 'a']++;
//    HashSet<(int, int, int)> res = new HashSet<(int, int, int)>();

//    for(int i = 2; i < s.Length; i++)
//    {
//        char c = s[i];
//        right[c - 'a']++;
//    }

//    for (int i = 1; i < s.Length - 1; i++) { 
//        char m = s[i];

//        for (int j = 0; j < left.Length; j++) {
//            if (left[j] > 0 && right[j] > 0)
//            {
//                res.Add((j, m - 'a', j));
//            }
//        }
//        left[m - 'a']++;
//        char nC = s[i + 1];
//        right[nC - 'a']--;
//    }

//    return res.Count();
//}

//Console.WriteLine(UniqueLength3PalindromicSubsequences("adc"));

//List<int> RotateArray(List<int> nums, int k)
//{
//    int left = 0, right = nums.Count - 1;
//    while (left < right)
//    {
//        int temp = nums[left];
//        nums[left] = nums[right];
//        nums[right] = temp;
//        left++;
//        right--;
//    }

//    left = 0; right = k - 1;
//    while (left < right)
//    {
//        int temp = nums[left];
//        nums[left] = nums[right];
//        nums[right] = temp;
//        left++;
//        right--;
//    }
//    left = k; right = nums.Count - 1;
//    while (left < right)
//    {
//        int temp = nums[left];
//        nums[left] = nums[right];
//        nums[right] = temp;
//        left++;
//        right--;
//    }
//    return nums;
//}

//PrintListArray4(RotateArray(new List<int>() { 1, 2, 3, 4, 5, 6, 7 }, 7));

//List<List<int>> CombinationSumII(List<int> nums, int target)
//{
//    List<List<int>> res = new List<List<int>>();
//    nums.Sort();

//    void BackTracking(int i, List<int> currents)
//    {
//        int total = currents.Sum();
//        if (total == target)
//        {
//            var candi = currents.ToList();
//            string sCandi = string.Join("", candi);
//            res.Add(candi);
//            return;
//        }
//        if (i == nums.Count) return;
//        int prev = -1;

//        for(int j = i; j < nums.Count; j++)
//        {
//            if (nums[j] == prev) continue;
//            if (total + nums[j] > target) continue;
//            List<int> newCurrents = currents.ToList();
//            newCurrents.Add(nums[j]);
//            BackTracking(j + 1, newCurrents);
//            prev = nums[j];
//        }
//    }

//    BackTracking(0, new List<int>());
//    return res;
//}

//var res = CombinationSumII(new List<int>() { 10, 1, 2, 7, 6, 1, 5 }, 8);

//PrintListArray3(res);

//void DoIt(List<string> s)
//{
//    string Encode(List<string> strings)
//    {
//        StringBuilder sb = new StringBuilder();
//        for (int i = 0; i < strings.Count; i++)
//        {
//            string s = strings[i];
//            sb.Append($"{s.Length}.{s}");
//        }

//        return sb.ToString();
//    }

//    List<string> Decode(string s)
//    {
//        List<string> res = new List<string>();
//        while (s.Length > 0)
//        {
//            var parts = s.Split('.');
//            int cPart = 0;
//            if (!int.TryParse(parts[0], out cPart))
//            {
//                return new List<string>();
//            }
//            else
//            {
//                int start = cPart.ToString().Count() + 1;
//                string cString = s.Substring(start, cPart);
//                res.Add(cString);
//                s = s.Substring(start + cPart);
//            }
//        }
//        return res;
//    }

//    var resEn = Encode(s);
//    Console.WriteLine(resEn);

//    PrintListArray5(Decode(resEn));
//}

//var s = new List<string>() { "lin.t", ".code", ".love", "you." };
//DoIt(s);

//int MinimumPathSum(int[,] grid)
//{
//    int row = grid.GetLength(0);
//    int col = grid.GetLength(1);
//    int[][] dp = new int[row + 1][];
//    for(int i = 0; i < row + 1; i++)
//    {
//        dp[i] = new int[col + 1];
//        Array.Fill(dp[i], int.MaxValue);
//    }

//    List<List<int>> directions = new List<List<int>>()
//    {
//        new List<int>() {0, 1 },
//        new List<int>() {1, 0 }
//    };
//    dp[row][col - 1] = 0;

//    for(int i = row - 1; i >= 0; i--)
//    {
//        for(int j = col - 1; j >= 0; j--)
//        {
//            dp[i][j] = grid[i, j] + Math.Min(dp[i + 1][j], dp[i][j + 1]);
//        }
//    }


//    return dp[0][0];
//}

////var grid = new int[,]
////{
////    { 1,3,1 },
////    { 1,5,1 },
////    { 4,2,1 },
////};

//var grid = new int[,]
//{
//    { 1,2,3 },
//    { 4,5,6 }
//};

//Console.WriteLine(MinimumPathSum(grid));

//List<List<int>> InsertInterval(List<List<int>> intervals, List<int> newInterval)
//{
//    List<List<int>> res = new List<List<int>>();

//    for(int i = 0; i < intervals.Count; i++)
//    {
//        var interval = intervals[i];
//        if (interval[1] < newInterval[0])
//        {
//            res.Add(interval);
//        }
//        else if (interval[0] > newInterval[1]) {
//            res.Add(interval);
//        }
//        else
//        {
//            newInterval[0] = Math.Min(newInterval[0], interval[0]);
//            newInterval[1] = Math.Max(newInterval[1], interval[1]);
//        }
//    }
//    res.Add(newInterval);
//    return res;
//}
//var data = new List<List<int>>()
//{
//    new List<int>(){ 1,3 },
//    new List<int>(){6,9 }
//};

//PrintListArray3(InsertInterval(data, new List<int>() { 2, 5 }));

//bool RobotBoundedinCircle(string instructs, int[,] grid)
//{
//    List<List<int>> directions = new List<List<int>>()
//    {
//        new List<int>() {0, 1},
//        new List<int>() {1, 0},
//        new List<int>() {0, -1},
//        new List<int>() {-1, 0}
//    };
//    int forwardTo = 0;
//    (int x, int y) = (0, 0);
//    for(int i = 0; i <  instructs.Length; i++)
//    {
//        char instruct = instructs[i];
//        if(instruct == 'L') {
//            if (forwardTo == 3) forwardTo = 0;
//            else forwardTo++;
//            continue; 
//        }
//        if(instruct == 'R')
//        {
//            if (forwardTo == 0) forwardTo = 3;
//            else forwardTo--;
//            continue;
//        }
//        var cDirect = directions[forwardTo];
//        x = x + cDirect[0];
//        y = y + cDirect[1];
//    }
//    if (x == 0 && y == 0 && instructs.Length > 0) return true;

//    return false;
//}

//int[,] grid = new int[100, 100];

//Console.WriteLine(RobotBoundedinCircle("GGLLGG", grid));

//int MissingNumber(List<int> nums)
//{
//    int res = nums.Count;
//    for(int i = nums.Count - 1; i >= 0; i--)
//    {
//        res += (i - nums[i]);
//    }
//    return res;
//}

//string DecodeString(string input)
//{
//    List<Stack<string>> stacks = new List<Stack<string>>();
//    StringBuilder sb = new StringBuilder();
//    stacks.Add(new Stack<string>());

//    for (int i = input.Length - 1; i >= 0; i--)
//    {
//        char c = input[i];
//        if (c == ']')
//        {
//            stacks.Add(new Stack<string>());
//            continue;
//        }
//        else if (c == '[')
//        {
//            string sNum = "";
//            for (int j = i - 1; j >= 0; j--)
//            {
//                char nC = input[j];
//                if (nC >= '0' && nC <= '9')
//                {
//                    sNum = nC + sNum;
//                }
//                else
//                {
//                    break;
//                }
//                i = j;
//            }
//            int num = int.Parse(sNum);
//            StringBuilder current = new StringBuilder();
//            var stack = stacks[stacks.Count - 1];
//            while (stack.Count > 0)
//            {
//                current.Append(stack.Pop());
//            }
//            string sCurrent = current.ToString();
//            current.Clear();
//            for(int j = 0; j < num; j++)
//            {
//                current.Append(sCurrent);
//            }
//            stacks[stacks.Count - 2].Push(current.ToString());
//            stacks.RemoveAt(stacks.Count - 1);
//        }
//        else
//        {
//            stacks[stacks.Count - 1].Push(c + "");
//        }
//    }

//    while (stacks[0].Count > 0)
//    {
//        sb.Append(stacks[0].Pop());
//    }
//    return sb.ToString();
//}

//string DecodeString(string s)
//{
//    Stack<string> stacks = new Stack<string>();
//    Stack<int> countStack = new Stack<int>();
//    string currentS = "";
//    int num = 0;

//    foreach (var c in s)
//    {
//        if (char.IsDigit(c))
//        {
//            num = num * 10 + (c - '0');
//        }
//        else if (c == '[')
//        {
//            stacks.Push(currentS);
//            countStack.Push(num);
//            currentS = "";
//            num = 0;
//        }
//        else if (c == ']') {
//            string prev = stacks.Pop();
//            int repeat = countStack.Pop();
//            currentS = prev + string.Concat( Enumerable.Repeat(currentS, repeat));
//        }
//        else
//        {
//            currentS += c;
//        }
//    }
//    return currentS;
//}

//Console.WriteLine(DecodeString("2[abc]3[cd]ef"));

//int LastStoneWeight(List<int> stones)
//{
//    PriorityQueue<int, int> priorityQueue = new PriorityQueue<int, int>();
//    for(int i = 0; i < stones.Count; i++)
//    {
//        priorityQueue.Enqueue(stones[i], -1 * stones[i]);
//    }
//    while(priorityQueue.Count > 1)
//    {
//        int x = priorityQueue.Dequeue();
//        int y = priorityQueue.Dequeue();
//        int res = Math.Abs(x - y);
//        if (res == 0) continue;
//        priorityQueue.Enqueue(res, -1 * res);
//    }
//    return priorityQueue.Count > 0 ? priorityQueue.Dequeue() : 0;
//}

//Console.WriteLine(LastStoneWeight(new List<int>() { 0, 0 }));

//bool CheckMoveLegal(List<List<string>> grid, int pR, int pC, string c)
//{
//    int row = grid.Count();
//    int col = grid[0].Count();
//    List<List<int>> directions = new List<List<int>>()
//    {
//        new List<int>(){0, 1},
//        new List<int>(){1, 1},
//        new List<int>(){1, 0},
//        new List<int>(){1, - 1},
//        new List<int>(){0, -1},
//        new List<int>(){-1, -1},
//        new List<int>(){-1, 0},
//    };
//    int current = 0;
//    foreach (var direction in directions)
//    {
//        int nR = pR + direction[0];
//        int nC = pC + direction[1];
//        if(nR < 0 || nC <0 || nR >= row || nC >= col || grid[nR][nC] == "." || grid[nR][nC] == c)
//        {
//            continue;
//        }
//        if (grid[nR][nC] != c)
//        {
//            do
//            {
//                nR = nR + direction[0];
//                nC = nC + direction[1];
//                if (nR < 0 || nC < 0 || nR >= row || nC >= col) break;
//                if (grid[nR][nC] == c) return true;
//            } while (grid[nR][nC] != c && nR >= 0 && nC >= 0 && nR < row && nC < col);
//        }
//    }

//    return false;
//}

//var grid = new List<List<string>>()
//{
//    new List<string>(){".",".",".",".",".",".",".","."},
//    new List<string>(){".","B",".",".","W",".",".","."},
//    new List<string>(){".",".","W",".",".",".",".","."},
//    new List<string>(){".",".",".","W","B",".",".","."},
//    new List<string>(){".",".",".",".",".",".",".","."},
//    new List<string>(){".",".",".",".","B","W",".","."},
//    new List<string>(){".",".",".",".",".",".","W","."},
//    new List<string>(){ ".", ".", ".", ".", ".", ".", ".", "B" }
//};

//Console.WriteLine(CheckMoveLegal(grid, 4, 3, "B"));

//int MinimumNumberSwapsMakeStringBalanced(string s)
//{
//    int total = 0;
//    int min = 0;

//    foreach (var c in s)
//    {
//        if(c == ']')
//        {
//            total--;
//            min = Math.Min(min, total);
//        }else
//        {
//            total++;
//        }
//    }

//    return (Math.Abs(min) + 1) / 2;
//}

//Console.WriteLine(MinimumNumberSwapsMakeStringBalanced("[]"));

//List<List<int>> PascalTriangle(int level)
//{
//    List<List<int>> result = new List<List<int>>();
//    result.Add(new List<int>());
//    if (level == 0) return result;
//    result[0].Add(1);

//    for(int i = 1; i < level; i++)
//    {
//        result.Add(new List<int>());
//        var prev = result[i - 1];
//        for (int j = 0; j < i + 1; j++)
//        {
//            if(j == i || j == 0)
//            {
//                result[i].Add(1);
//                if(j == level - 1)  break;
//                continue;
//            }
//            result[i].Add(prev[j - 1] + prev[j]);
//        }
//    }
//    return result;
//}

//PrintListArray3(PascalTriangle(4));

//bool FlipEquiv(TreeNode? root1, TreeNode? root2)
//{
//    bool res = true;
//    if (root1 == null && root2 == null) return res;

//    if (root1?.Left?.Value == root2?.Left?.Value && root1?.Right?.Value == root2?.Right?.Value)
//    {
//        res &= FlipEquiv(root1?.Left, root2?.Left);
//        res &= FlipEquiv(root1?.Right, root2?.Right);
//    }
//    else if(root1?.Left?.Value == root2?.Right?.Value && root1?.Right?.Value == root2?.Left?.Value)
//    {
//        res &= FlipEquiv(root1?.Left, root2?.Right);
//        res &= FlipEquiv(root1?.Right, root2?.Left);
//    }
//    else
//    {
//        res = false;
//    }
//    return res;
//}

//Console.WriteLine(FlipEquiv(treeNode4, treeNode41));

//List<int> ArrayWithElementsNotEqualAverageNeighbors(List<int> nums)
//{
//    for(int i = 1; i < nums.Count - 1; i++)
//    {
//        if (nums[i] == (nums[i - 1] + nums[i + 1]) / 2)
//        {
//            int temp = nums[i + 1];
//            nums[i + 1] = nums[i];
//            nums[i] = temp;
//        }
//    }
//    return nums;
//}

//PrintListArray4(ArrayWithElementsNotEqualAverageNeighbors(new List<int>() { 6, 2, 0, 9, 7 }));

//char[,] SurroundedRegions(char[,] grid)
//{
//    int row = grid.GetLength(0);
//    int col = grid.GetLength(1);
//    HashSet<(int x, int y)> cannotSurround = new HashSet<(int x, int y)>();

//    for (int i = 0; i < row; i++)
//    {
//        if (grid[i, 0] == 'O') DFS(i, 0, true);
//        if (grid[i, col - 1] == 'O') DFS(i, col - 1, true);
//    }

//    for (int i = 0; i < col; i++)
//    {
//        if (grid[0, i] == 'O') DFS(0, i, true);
//        if (grid[row - 1, i] == 'O') DFS(row - 1, i, true);
//    }

//    for (int i = 1; i < row - 1; i++)
//    {
//        for (int j = 1; j < col - 1; j++) {
//            if (grid[i, j] == 'O' && !cannotSurround.Contains((i, j))) grid[i, j] = 'X';
//        }
//    }

//    void DFS(int x, int y, bool isCheckBoundary = false)
//    {
//        int[][] directions = new int[4][]
//        {
//            new int[2]{ 0, 1 },
//            new int[2]{ 1, 0 },
//            new int[2]{ -1, 0 },
//            new int[2]{ 0, -1 },
//        };
//        if (grid[x, y] == 'O')
//        {
//            if (isCheckBoundary)
//            {
//                if (cannotSurround.Contains((x, y))) return;
//                cannotSurround.Add((x, y));
//            }
//            else if (cannotSurround.Contains((x, y))) return;
//            else grid[x, y] = 'X';
//        }
//        else return;

//        foreach (var direction in directions)
//        {
//            int nX = direction[0] + x;
//            int nY = direction[1] + y;
//            if(nX >= row || nY >= col || nX < 0 || nY < 0) continue;
//            DFS(nX, nY, isCheckBoundary);
//        }
//        return;
//    }

//    return grid;
//}

//var grid = new char[4, 4]
//{
//    { 'X', 'X', 'X', 'X' },
//    { 'X', 'O', 'O', 'X' },
//    { 'X', 'X', 'O', 'X' },
//    { 'X', 'O', 'O', 'X' }
//};

//PrintMatrix3(SurroundedRegions(grid));

//int ReverseInteger(int num)
//{
//    int sign = 1;
//    if(num < 0) sign = -1;
//    int newNum = 0;
//    while (num > 0)
//    {
//        int excess = num % 10;
//        num = num / 10;
//        newNum = newNum * 10 + excess;
//        if (newNum > int.MaxValue / 10 && num > 0 
//            || newNum == int.MaxValue / 10 && num > 8 && sign == 1
//            || newNum == int.MaxValue / 10 && num > 7 && sign == -1) return 0;
//    }
//    return newNum;
//}

//Console.WriteLine(ReverseInteger(1423456789));

//bool PalindromeNumber(int num)
//{
//    if (num < 0) return false;
//    string sNum = num.ToString();
//    int left = 0;
//    int right = sNum.Length - 1;
//    while(left < right)
//    {
//        if (sNum[left] != sNum[right]) return false;
//        left++;
//        right--;
//    }
//    return true;
//}

//Console.WriteLine(PalindromeNumber(1221));

//int XtothepowerofN(int x, int n)
//{
//    int result = 1;
//    while(n > 0)
//    {
//        if (n % 2 == 1)
//        {
//            result *= x;
//            x *= x;
//        }
//        else
//        {
//            x *= x;
//        }
//        n = n / 2;
//    }
//    return result;
//}

//Console.WriteLine(XtothepowerofN(5, 3));

//string ZigZagConversion(string s, int rows)
//{
//    int toWard = 1;
//    int pos = 0;
//    int cRow = 0;
//    int len = s.Length;
//    var result = new List<List<char>>();
//    for (int i = 0; i < rows; i++)
//    {
//        result.Add(new List<char>());
//    }
//    while (pos < len)
//    {
//        if (cRow == 0) toWard = 1;
//        if (cRow == rows - 1) toWard = -1;
//        result[cRow].Add(s[pos]);
//        pos++;
//        cRow += toWard;
//    }
//    string res = "";
//    for (int i = 0; i < rows; i++)
//    {
//        res += string.Join("", result[i]);
//    }
//    return res;
//}

//Console.WriteLine(ZigZagConversion("PAYPALISHIRING", 3));

//string FindUniqueBinaryString(List<string> nums)
//{
//    int len = nums[0].Length;
//    HashSet<string> set = new HashSet<string>();
//    for(int i = 0; i< nums.Count; i++)
//    {
//        set.Add(nums[i]);
//    }
//    string BackTracking(List<char> newOne)
//    {
//        var result = "";
//        if(newOne.Count == len)
//        {
//            var res = string.Join("", newOne);
//            if (!set.Contains(res)) return res;
//            return "";
//        }
//        newOne.Add('0');
//        result = BackTracking(newOne);
//        newOne.RemoveAt(newOne.Count - 1);
//        if (result != "") return result;

//        newOne.Add('1');
//        result = BackTracking(newOne);
//        newOne.RemoveAt(newOne.Count - 1);
//        return result;
//    }
//    return BackTracking(new List<char>());
//}

//Console.WriteLine(FindUniqueBinaryString(new List<string>()
//{
//    "111","011","001","000"
//}));

//int CoinChange2(int amount, List<int> coins)
//{
//    int[] dp = new int[amount + 1];
//    dp[0] = 1;
//    foreach (int coin in coins)
//    {
//        for (int i = coin; i < amount + 1; i++)
//        {
//            dp[i] += dp[i - coin];
//        }
//    }
//    return dp[amount];
//}

//Console.WriteLine(CoinChange2(5, new List<int>() { 1, 2, 5 }));

//bool BalancedBinaryTree(TreeNode root)
//{

//    int DFS(TreeNode root)
//    {
//        if (root == null) return 0;
//        int res = 1;
//        int left = DFS(root.Left);
//        int right = DFS(root.Right);
//        res += Math.Max(left, right);
//        return res;
//    }

//    int left = DFS(root.Left);
//    int right = DFS(root.Right);
//    if (right == left) return true;
//    if(left > right)
//    {
//        (left, right) = (right, left);
//    }
//    if (right - 1 > left) return false;
//    return true;
//}

//Console.WriteLine(BalancedBinaryTree(treeNode4));

//int KthLargestElementInArray(int[] nums, int k)
//{
//    k = nums.Count() - k;
//    int quickSelect(int l, int r)
//    {
//        int pivot = nums[r];
//        int p = l;

//        for(int i = l; i < r; i++)
//        {
//            if (nums[i] <= pivot)
//            {
//                (nums[p], nums[i]) = (nums[i], nums[p]);
//                p++;    
//            }
//        }
//        (nums[p], nums[r]) = (nums[r], nums[p]);
//        if (p > k) return quickSelect(l, p - 1);
//        else if (p < k) return quickSelect(p + 1, r);
//        else return nums[p];
//    }

//    return quickSelect(0, nums.Count() - 1);
//}
//Console.WriteLine(KthLargestElementInArray(new int[] { 3, 2, 1, 5, 6, 4 }, 2));

//int Roman2Integer(string s)
//{
//    int result = 0;
//    Dictionary<char, int> vals = new Dictionary<char, int>();
//    vals['I'] = 1;
//    vals['V'] = 5;
//    vals['X'] = 10;
//    vals['L'] = 50;
//    vals['C'] = 100;
//    vals['D'] = 500;
//    vals['M'] = 1000;

//    for(int i = 0; i < s.Length; i++)
//    {
//        char c = s[i];
//        char nC = i + 1 < s.Length ? s[i + 1] : ' ';
//        if (vals.ContainsKey(nC) && vals[c] < vals[nC])
//        {
//            result -= vals[c];
//        }
//        else
//        {
//            result += vals[c];
//        }
//    }
//    return result;
//}

//Console.WriteLine(Roman2Integer("III"));

//int MinimumDifferenceBetweenHighestandLowestofKScores(List<int> nums, int k)
//{
//    if (k == 1) return 0;
//    PriorityQueue<int, int> priorityQueue = new PriorityQueue<int, int>();
//    int smallest = int.MaxValue;
//    for (int i = 0; i < nums.Count; i++)
//    {
//        priorityQueue.Enqueue(nums[i], nums[i]);
//    }

//    for (int i = 0; i < nums.Count() - 1; i++)
//    {
//        int cNum = priorityQueue.Dequeue();
//        int val = Math.Abs(cNum - priorityQueue.Peek());
//        if (val < smallest) smallest = val;
//    }

//    return smallest;
//}

//Console.WriteLine(MinimumDifferenceBetweenHighestandLowestofKScores(new List<int>()
//{
//    9,4,1,7 
//}, 2));

//string FindKthLargestIntegerinArray(string[] nums, int k)
//{
//    if (k == 0) return "";
//    k = nums.Length - k;

//    string DFS(int l, int r)
//    {
//        int pivot = int.Parse(nums[r]);
//        int p = l;
//        for (int i = l; i < r; i++) {
//            int cNum = int.Parse(nums[i]);
//            if(cNum <= pivot)
//            {
//                (nums[i], nums[p]) = (nums[p], nums[i]);
//                p++;
//            }
//        }
//        (nums[p], nums[r]) = (nums[r], nums[p]);

//        if (p < k) return DFS(p + 1, r);
//        else if (p > k) return DFS(l, p - 1);
//        else return nums[p];
//    }

//    return DFS(0, nums.Length - 1);
//}

//Console.WriteLine(FindKthLargestIntegerinArray(new string[] { "0", "0" }, 2));

//List<List<int>> Combinations(int n, int k)
//{
//    List<List<int>> res = new List<List<int>>();
//    void BackTracking(List<int> nums, int start)
//    {
//        if (nums.Count == k) 
//        { 
//            res.Add(nums.ToList()); 
//            return; 
//        }

//        for (int i = start; i <= n; i++) { 
//            nums.Add(i);
//            BackTracking(nums, i + 1);
//            nums.RemoveAt(nums.Count - 1);
//        }
//    }
//    BackTracking(new List<int>(), 1);
//    return res;
//}

//PrintListArray3(Combinations(4, 2));

//int CheapestFlightswithinKStops(List<List<int>> flights, int src, int dst, int k)
//{
//    Dictionary<int, List<(int city, int cost)>> paths = new Dictionary<int, List<(int city, int cost)>>();
//    Dictionary<int, int> cost = new Dictionary<int, int>();
//    Queue<int> cities = new Queue<int>();
//    int level = 0;
//    int needVisit = 0;
//    int minVal = int.MaxValue;

//    for(int i = 0; i < flights.Count; i++)
//    {
//        var flight = flights[i];

//        if (!paths.ContainsKey(flight[0])) paths[flight[0]] = new List<(int city, int cost)>();
//        paths[flight[0]].Add((flight[1], flight[2]));
//    }

//    cities.Enqueue(src);
//    cost[src] = 0;
//    needVisit = cities.Count;
//    int hasVisited = 0;
//    while(level <= k && cities.Count > 0)
//    {
//        var cCity = cities.Dequeue();
//        if (!paths.ContainsKey(cCity)) continue;
//        var nCity = paths[cCity];
//        hasVisited++;
//        foreach (var c in nCity) {
//            cities.Enqueue(c.city);
//            if(!cost.ContainsKey(c.city)) cost[c.city] = 0;
//            int newCode = cost[cCity] + c.cost;
//            cost[c.city] = cost[c.city] <= newCode ? cost[c.city] : newCode;
//            if(c.city == dst && cost[c.city] < minVal)
//            {
//                minVal = cost[c.city];
//            }
//        }
//        if(hasVisited == needVisit)
//        {
//            needVisit = cities.Count;
//            hasVisited = 0;
//            level++;
//        }
//    }
//    return minVal;
//}

//var flights = new List<List<int>>()
//{
//    new List<int>(){ 0,1,100 },
//    new List<int>(){1,2,100 },
//    new List<int>(){ 0,2,500 }
//};
//Console.WriteLine(CheapestFlightswithinKStops(flights, 0, 2, 1));

//string LongestCommonPrefix(List<string> strs)
//{
//    string result = strs[0];
//    for(int i = 1; i < strs.Count; i++)
//    {
//        string s = strs[i];
//        if(result.Length < s.Length) (result, s) = (s,  result);
//        StringBuilder res = new StringBuilder();
//        for (int j = 0; j < s.Length; j++)
//        {
//            if (result[j] == s[j])
//            {
//                res.Append(result[j]);
//            }
//        }
//        if (res.Length == 0) return "";
//        result = res.ToString();
//    }
//    return result;
//}

//Console.WriteLine(LongestCommonPrefix(new List<string>() { "dog", "racecar", "car" }));

//void LockingTree(List<int> parent, List<string> commands, int[,] actions)
//{
//    TreeNode root = null;
//    TreeNode[] nodes = new TreeNode[parent.Count];
//    Dictionary<int, int> locked = new Dictionary<int, int>();
//    void init()
//    {
//        for(int i = 0; i < parent.Count; i++)
//        {
//            TreeNode treeNode = new TreeNode(i);
//            nodes[i] = treeNode;
//            if (parent[i] == -1)
//            {
//                root = treeNode;
//                continue;
//            }

//            if(i + 1 < parent.Count && parent[i] == parent[i + 1])
//            {
//                var left = new TreeNode(i);
//                var right = new TreeNode(i + 1);
//                nodes[parent[i]].Left = left;
//                nodes[parent[i]].Right = right;
//                nodes[i] = left;
//                nodes[i + 1] = right;
//                i++;
//            }
//            else
//            {
//                var left = new TreeNode(i);
//                nodes[parent[i]].Left = left;
//                nodes[i] = left;
//            }
//        }
//    };
//    bool lockIt(int node, int user)
//    {
//        if (!locked.ContainsKey(node))
//        {
//            locked.Add(node, user);
//            return true;
//        }
//        return false;
//    }
//    bool unLockIt(int node, int user) {
//        if (locked.ContainsKey(node) && locked[node] == user)
//        {
//            locked.Remove(node);
//            return true;
//        }
//        return false;
//    }
//    bool upgradeIt(int node, int user)
//    {
//        if (locked.ContainsKey(node)) return false;
//        bool pLocked = false;
//        bool hasLockedDecendent = false;
//        int pNode = node;
//        while (true)
//        {
//            pNode = parent[pNode];
//            if (pNode == -1) break;
//            if (locked.ContainsKey(pNode))
//            {
//                pLocked = true;
//            }
//        }
//        Queue<TreeNode> queue = new Queue<TreeNode>();
//        var cRoot = nodes[node];
//        queue.Enqueue(cRoot);

//        while (queue.Count > 0) { 
//            var cNode = queue.Dequeue();
//            if(cNode.Value.Value != null && locked.ContainsKey(cNode.Value.Value))
//            {
//                hasLockedDecendent = true;
//                locked.Remove(cNode.Value.Value);
//            }
//            if(cNode.Left != null) queue.Enqueue(cNode.Left);
//            if(cNode.Right != null) queue.Enqueue(cNode.Right);
//        }

//        if (pLocked == false && hasLockedDecendent == true)
//        {
//            locked[node] = user;
//            return true;
//        }
//        return false;
//    }


//    for (int i = 0; i < commands.Count; i++) {
//        if (commands[i] == "LockingTree")
//        {
//            init();
//            Console.WriteLine("null");
//        }
//        else if (commands[i] == "lock")
//        {
//            Console.WriteLine(lockIt(actions[i - 1, 0], actions[i - 1, 1]));
//        }
//        else if (commands[i] == "unlock")
//        {
//            Console.WriteLine(unLockIt(actions[i - 1, 0], actions[i - 1, 1]));
//        }
//        else if (commands[i] == "upgrade")
//        {
//            Console.WriteLine(upgradeIt(actions[i - 1, 0], actions[i - 1, 1]));
//        }
//    }

//    Console.WriteLine();
//}

//LockingTree(
//    new List<int>() { -1, 0, 0, 1, 1, 2, 2 },
//    new List<string>() { "LockingTree", "lock", "unlock", "unlock", "lock", "upgrade", "lock" },
//    new int[,] { { 2, 2 }, { 2, 3 }, { 2, 2 }, { 4, 5 }, { 0, 1 }, { 0, 1 } });

//(int, List<int>) RemoveDuplicatesfromSortedArray(List<int> nums)
//{
//    int p = 0;
//    for(int i = 1; i < nums.Count; i++)
//    {
//        int cNum = nums[i];
//        int pNum = nums[p];
//        if (cNum == pNum) continue;
//        p++;
//        if(p != i)
//        {
//            (nums[p], nums[i]) = (nums[i], nums[p]);
//        }
//    }

//    return (p + 1, nums);
//}

//var data = RemoveDuplicatesfromSortedArray(new List<int>() { 0, 0, 1, 1, 1, 2, 2, 3, 3, 4 });
//Console.WriteLine(data.Item1);
//PrintListArray4(data.Item2);

//bool UglyNumber(int num)
//{
//    List<int> primes = new List<int>() { 2, 3, 5 };
//    foreach (int prime in primes)
//    {
//        if(num % prime == 0)
//        {
//            while(num > 1)
//            {
//                num /= prime;
//            }
//        }
//    }
//    return num == 1;
//}

//Console.WriteLine(UglyNumber(19));

//int MinimumCostTickets(int[] days, int[] costs)
//{
//    int[] dp = new int[days.Length + 1];
//    int[] dayTravel = new int[3] { 1, 7, 30 };
//    Array.Fill(dp, int.MaxValue);
//    dp[days.Length] = 0;

//    int BackTracking(int i)
//    {
//        if (i == days.Length) return dp[days.Length];
//        if (dp[i] != int.MaxValue) return dp[i];

//        for (int k = 0; k < costs.Length; k++)
//        {
//            int j = i;
//            int cost = costs[k];
//            int day = dayTravel[k];
//            while (j < days.Length && days[j] < days[i] + day)
//            {
//                j++;
//            }
//            dp[i] = Math.Min(dp[i], cost + BackTracking(j));
//        }
//        return dp[i];
//    }
//    BackTracking(0);
//    return dp[0];
//}

//Console.WriteLine(MinimumCostTickets(new int[] { 3, 4, 6, 7, 8, 9 }, new int[] { 2, 7, 15 }));

//int LengthofLastWord(string s)
//{
//    int end = s.Length - 1;
//    //remove space at end;
//    for(; end  >= 0; end--)
//    {
//        if (s[end] != ' ') break;
//    }
//    int nextSpace = end;
//    for(; nextSpace >= 0; nextSpace--)
//    {
//        if (s[nextSpace] == ' ') break;
//    }
//    return end - nextSpace;
//}

//Console.WriteLine(LengthofLastWord("   hello word  "));

//int NumberofPairsofInterchangeableRectangles(int[][] rectangles)
//{
//    Dictionary<float, int> map = new Dictionary<float, int>();
//    for (int i = 0; i < rectangles.Length; i++)
//    {
//        var current = rectangles[i];
//        if (!map.ContainsKey((float)current[0] / current[1])) map[(float)current[0] / current[1]] = 0;
//        map[(float)current[0] / current[1]] = 1 + map[(float)current[0] / current[1]];
//    }
//    int res = 0;
//    foreach (var item in map.Keys)
//    {
//        var val = map[item];
//        if (val > 1)
//        {
//            res += (val * (val - 1)) / 2;
//        }
//    }
//    return res;
//}

//Console.WriteLine(NumberofPairsofInterchangeableRectangles(new int[4][] { new int[2] { 4, 8 }, new int[2] { 3, 6 }, new int[2] { 10, 20 }, new int[2] { 15, 30 } }));

//int CoinChange(int[] coins, int amount)
//{
//    int[] dp = new int[amount + 1];
//    Array.Fill(dp, amount + 1);
//    dp[0] = 0;
//    for(int i = 1; i <= amount; i++)
//    {
//        foreach (var c in coins)
//        {
//            if (i - c < 0) break;
//            dp[i] = Math.Min(dp[i], 1 + dp[i - c]);
//        }
//    }
//    if (dp[amount] == amount + 1)
//        return -1;
//    return dp[amount];
//}

//Console.WriteLine(CoinChange(new int[] { 1, 2, 5 }, 5));

//int MaximumProductoftheLengthofTwoPalindromicSubsequences(string s)
//{
//    int MaxProduct(string s)
//    {
//        int len = s.Length;
//        int maxNum = 1 << len;
//        List<(int, int)> palins = new List<(int, int)>();
//        int max = 1;

//        for(int i = 1; i < maxNum; i++)
//        {
//            string sub = getSub(s, i);
//            if (isPalin(sub))
//            {
//                palins.Add((i, sub.Length));
//            }
//        }

//        for (int i = 0; i < palins.Count; i++) {
//            for (int j = i + 1; j < palins.Count; j++) { 
//                var p1  = palins[i];
//                var p2 = palins[j];
//                if ((p1.Item1 & p2.Item1) == 0)
//                    max = Math.Max(max, p1.Item2 * p2.Item2);
//            }
//        }
//        return max;
//    }
//    string getSub(string s, int num)
//    {
//        StringBuilder sb = new StringBuilder();
//        for (int i = 0; i < s.Length; i++)
//        {
//            if ((num & (1 << i)) != 0)
//            {
//                sb.Append(s[i]);
//            }
//        }
//        return sb.ToString();
//    }
//    bool isPalin(string s)
//    {
//        int l = 0, r = s.Length - 1;
//        while (l < r)
//        {
//            if (s[l] != s[r]) { return false; }
//            l++;
//            r--;
//        }
//        return true;
//    }
//    return MaxProduct(s);
//}

//Console.WriteLine(MaximumProductoftheLengthofTwoPalindromicSubsequences("leetcodecom"));

//(int, List<int>) RemoveElement(List<int> nums, int k)
//{
//    int l = 0;
//    int r = nums.Count - 1;
//    while(l < r)
//    {
//        if (nums[l] == k)
//        {
//            if (nums[r] != k)
//            {
//                (nums[l], nums[r]) = (nums[r],  nums[l]);
//                l++;
//                r--;
//            }
//            else
//            {
//                r--;
//            }
//        }
//        else
//        {
//            l++;
//        }
//    }
//    return (l + 1, nums.Skip(0).Take(l + 1).ToList());
//}

//var res = RemoveElement(new List<int>() { 0, 1, 2, 2, 3, 0, 4, 2 }, 2);

//Console.WriteLine(res.Item1);
//PrintListArray4(res.Item2);

//void DetectSquares(List<string> commands, List<int[]> locations)
//{
//    List<(int, int)> points = new List<(int, int)>();
//    Dictionary<double, List<(int, int)>> distances = new Dictionary<double, List<(int, int)>>();

//    void AddIt(int[] location)
//    {
//        if (points.Count != 0)
//        {
//            int len = points.Count;
//            for (int i = 0; i < points.Count; i++)
//            {
//                double dist = CountDist(points[i], location);
//                if (!distances.ContainsKey(dist)) distances[dist] = new List<(int, int)>();
//                distances[dist].Add((i, len));
//            }
//        }
//        points.Add((location[0], location[1]));
//    }

//    int CountIt(int[] location)
//    {
//        HashSet<(int, int, double)> res = new HashSet<(int, int, double)>();

//        if (points.Count >= 3)
//        {
//            for (int i = 0; i < points.Count; i++)
//            {
//                double dist = CountDist(points[i], location);
//                if (distances.ContainsKey(dist) && distances[dist].Count >= 2)
//                {
//                    List<(int p1, int p2, double d)> potentials = new List<(int p1, int p2, double d)>();
//                    HashSet<(int p1, double d)> existed = new HashSet<(int p1, double d)>();

//                    foreach (var p in distances[dist])
//                    {
//                        double dist1 = CountDist(points[p.Item1], location);
//                        double dist2 = CountDist(points[p.Item2], location);
//                        int i1 = p.Item1, i2 = p.Item2;
//                        if (i1 > i2) (i1, i2) = (i2, i1);
//                        if (dist1 == dist && dist2 > dist && !existed.Contains((i2, dist2)))
//                        {
//                            potentials.Add((p.Item1, p.Item2, dist2));
//                            existed.Add((p.Item2, dist2));
//                        }
//                        else if (dist2 == dist && dist1 > dist && !existed.Contains((i2, dist1)))
//                        {
//                            potentials.Add((p.Item2, p.Item1, dist1));
//                            existed.Add((p.Item1, dist1));
//                        }
//                    }
//                    foreach (var potential in potentials)
//                    {
//                        foreach (var p in distances[dist])
//                        {
//                            double dist1 = CountDist(points[potential.p1], new int[] { points[p.Item1].Item1, points[p.Item1].Item2 });
//                            double dist2 = CountDist(points[potential.p1], new int[] { points[p.Item2].Item1, points[p.Item2].Item2 });
//                            if (dist1 == potential.d)
//                            {
//                                int i1 = potential.p1, i2 = p.Item1;
//                                if (i1 > i2) (i1, i2) = (i2, i1);
//                                res.Add((i1, i2, dist1));
//                            }
//                            if (dist2 == potential.d)
//                            {
//                                int i1 = potential.p1, i2 = p.Item2;
//                                if (i1 > i2) (i1, i2) = (i2, i1);
//                                res.Add((i1, i2, dist2));
//                            }
//                        }
//                    }
//                }
//            }
//        }

//        return res.Count();
//    }
//    double CountDist((int, int) a, int[] b)
//    {
//        return Math.Sqrt(Math.Pow(a.Item1 - b[0], 2) + Math.Pow(a.Item2 - b[1], 2));
//    }

//    for (int i = 0; i < commands.Count; i++)
//    {
//        var cmd = commands[i];
//        var location = locations[i].ToArray();
//        if (cmd == "add")
//        {
//            AddIt(location);
//            Console.WriteLine("-");
//        }
//        else if (cmd == "count")
//        {
//            Console.WriteLine(CountIt(location));
//        }
//    }
//}

//List<string> commands = new List<string>() { "DetectSquares", "add", "add", "add", "count", "count", "add", "count" };
//List<int[]> localtions = new List<int[]>()
//{
//    new int[]{},
//    new int[]{3, 10},
//    new int[]{11, 2},
//    new int[]{3, 2},
//    new int[]{11, 10},
//    new int[]{14, 8},
//    new int[]{11, 2},
//    new int[]{11, 10}
//};
////DetectSquares(commands, localtions);


//void DetectSquares2(List<string> commands, List<int[]> locations)
//{
//    Dictionary<(int x, int y), int> countPoint = new Dictionary<(int x, int y), int>();

//    void Add(int[] point)
//    {
//        var key = (point[0], point[1]);
//        if (!countPoint.ContainsKey(key)) { countPoint[key] = 0; }
//        countPoint[key]++;
//    }

//    int Count(int[] point)
//    {
//        int x1 = point[0];
//        int y1 = point[1];
//        int result = 0;

//        foreach (var p in countPoint)
//        {
//            int x = p.Key.x;
//            int y = p.Key.y;

//            if (y1 != y || x1 == x) continue;

//            int dis = Math.Abs(x - x1);

//            var p1 = (x, y + dis);
//            var p2 = (x1, y + dis);
//            var p3 = (x, y - dis);
//            var p4 = (x1, y - dis);

//            if (countPoint.ContainsKey(p1) && countPoint.ContainsKey(p2))
//                result += p.Value * countPoint[p1] * countPoint[p2];

//            if (countPoint.ContainsKey(p3) && countPoint.ContainsKey(p4))
//                result += p.Value * countPoint[p3] * countPoint[p4];
//        }
//        return result;
//    }

//    for (int i = 0; i < commands.Count; i++)
//    {
//        var cmd = commands[i];
//        var location = locations[i].ToArray();
//        if (cmd == "add")
//        {
//            Add(location);
//            Console.WriteLine("-");
//        }
//        else if (cmd == "count")
//        {
//            Console.WriteLine(Count(location));
//        }
//    }
//}
//DetectSquares2(commands, localtions);


//Dictionary<int, List<TreeNode>> memo = new();
//List<string> ConvertToList(TreeNode root)
//{
//    List<string> res = new List<string>();
//    Queue<TreeNode?> queue = new Queue<TreeNode?>();
//    queue.Enqueue(root);
//    while (queue.Count > 0)
//    {
//        var node = queue.Dequeue();
//        if (node == null) res.Add("_");
//        else
//        {
//            res.Add(node.Value.ToString());
//            queue.Enqueue(node.Left);
//            queue.Enqueue(node.Right);
//        }
//    }
//    return res;
//}


//IList<TreeNode> AllPossibleFBT(int n)
//{
//    if(n % 2 == 0) return new List<TreeNode>();
//    if (n == 1) return new List<TreeNode> { new TreeNode(0) };
//    if (memo.ContainsKey(n)) return memo[n];
//    var result = new List<TreeNode>();

//    for(int l = 1;  l < n; l += 2)
//    {
//        int r = n - 1 - l;
//        var lPart = AllPossibleFBT(l);
//        var rPart = AllPossibleFBT(r);
//        foreach (TreeNode node in lPart) {
//            foreach (TreeNode node2 in rPart) {
//                var root = new TreeNode(0, node, node2);
//                result.Add(root);
//            }
//        }
//    }

//    memo[n] = result;
//    return result;
//}
//var res = AllPossibleFBT(7);

//foreach (var item in res)
//{
//    var list = ConvertToList(item);
//    PrintListArray5(list);
//    Console.WriteLine();
//}

//string Integer2Roman(int num)
//{
//    if (num > 3999 || num <= 0) return "";
//    List<(string, int)> map = new List<(string, int)>
//    {
//        ("I", 1),
//        ("IV", 4),
//        ("V", 5),
//        ("IX", 9),
//        ("X", 10),
//        ("XL", 40),
//        ("L", 50),
//        ("XC", 90),
//        ("C", 100),
//        ("CD", 400),
//        ("D", 500),
//        ("CM", 900),
//        ("M", 1000)
//    };
//    string res = "";
//    for(int i = map.Count - 1; i >= 0; i--)
//    {
//        var level = map[i];
//        int remain = num / level.Item2;
//        if(remain > 0)
//        {
//            res += string.Concat(Enumerable.Repeat(level.Item1, remain));
//        }
//        num = num % level.Item2;
//    }
//    return res;
//}

//Console.WriteLine(Integer2Roman(3749));

//int MaximumLengthConcatenatedStringwithUniqueCharacters(List<string> strings)
//{
//    int len = strings.Count;
//    int maxLen = 0;

//    void BackTracking(int i, string str)
//    {
//        if (str.ToHashSet().Count() != str.Length) return;

//        int cLen = str.Length;
//        maxLen = Math.Max(maxLen, cLen);

//        for (int k = i; k < len; k++) {
//            string s = strings[k];
//            BackTracking(i + 1, str + s);
//        }
//    }
//    BackTracking(0, "");

//    return maxLen;
//}

//Console.WriteLine(MaximumLengthConcatenatedStringwithUniqueCharacters(new List<string> { "cha", "r", "act", "ers" }));

//int GridGame(int[][] grid)
//{
//    int len = grid[0].Length;
//    int[] pre1 = grid[0].ToArray();
//    int[] pre2 = grid[1].ToArray();
//    int maxRB1 = 0;
//    int maxIndex = 0;

//    for(int i = 1; i <  len; i++)
//    {
//        pre1[i] = pre1[i - 1] + pre1[i];
//        pre2[i] = pre2[i - 1] + pre2[i];
//    }
//    for (int i = 0; i < len; i++) {
//        int cMax = pre1[i] + (pre2[len - 1] - pre2[i] + grid[1][i]);
//        if (cMax > maxRB1) { 
//            maxRB1 = cMax;
//            maxIndex = i;
//        }
//    }
//    return Math.Max(pre2[maxIndex] - grid[1][maxIndex],
//        pre1[len - 1] - pre1[maxIndex]);
//}

//Console.WriteLine(GridGame(new int[][]
//{
//    new int[]{3,3 },
//    new int[]{ 8, 5 }
//}));

//List<string> UniqueEmailAddresses(List<string> emails)
//{
//    HashSet<string> uniqueEmail = new HashSet<string>();
//    for (int i = 0; i < emails.Count; i++) {
//        var pEmail = emails[i].Split("@");
//        var pLocal = pEmail[0].Split(".");
//        pLocal = string.Join("", pLocal).Split("+");
//        uniqueEmail.Add(pLocal[0] + "@" + pEmail[1]);
//    }
//    return uniqueEmail.ToList();
//}

//PrintListArray5(UniqueEmailAddresses(new List<string>
//{
//    "a@leetcode.com","b@leetcode.com","c@leetcode.com"
//}));

//Node ReverseLinkedListII(Node root, int left, int right)
//{
//    Node dummy = new Node(0); dummy.Next = root;
//    var after = dummy;
//    var before = root;
//    int l = 0, r = 1;
//    Node prev = null;
//    Node connectLeft = dummy;
//    while (r <= right)
//    {
//        if (l < left)
//        {
//            connectLeft = after;
//            after = after.Next;
//            before = before.Next;
//        }
//        else
//        {
//            var temp = before.Next;
//            after.Next = prev;
//            before.Next = after;
//            prev = after;
//            after = before;
//            before = temp;
//        }
//            l++;
//            r++;
//    }

//    connectLeft.Next.Next = before;
//    connectLeft.Next = after;
//    return dummy.Next;
//}

//PrintLinkedList(ReverseLinkedListII(node1, 1, 1));

//Node ReverseLinkedListII(Node root, int left, int right)
//{
//    var dummy = new Node(0);
//    dummy.Next = root;
//    (Node connectLeft, Node after, Node before, Node prev) = (dummy, dummy, dummy, null);
//    for(int l = 0; l < left; l++)
//    {
//        connectLeft = after;
//        after = after.Next;
//        before = before.Next;
//    }
//    for (int r = left; r <= right; r++) {
//        var temp = before.Next;
//        before.Next = after;
//        after.Next = prev;
//        prev = after;
//        after = before;
//        before = temp;
//    }
//    connectLeft.Next.Next = before;
//    connectLeft.Next = after;
//    return dummy.Next;
//}
//PrintLinkedList(ReverseLinkedListII(node1, 3, 5));

//List<int> FindMissingObservations(List<int> rolls, int mean, int miss)
//{
//    int cTotal = rolls.Sum();
//    int total = mean * (rolls.Count + miss);
//    int need = total - cTotal;
//    List<int> result = new List<int>();

//    while(need > 0)
//    {
//        int cand = int.Min(need - miss + 1, 6);
//        result.Add(cand);
//        need -= cand;
//        miss--;
//    }
//    return result;
//}

//PrintListArray4(FindMissingObservations(new List<int>() { 1, 5, 6 },3, 4));

//int MinCostClimbingStairs(int[] costs)
//{
//    costs.Append(0);
//    for(int i = costs.Length - 3; i >= 0; i--)
//    {
//        costs[i] += Math.Min( costs[i + 1], costs[i + 2]);
//    }
//    return Math.Min(costs[0], costs[1]);
//}

//Console.WriteLine(MinCostClimbingStairs(new int[] { 1, 1,1, 1,1 ,1 ,1 ,1 }));

//List<string> RestoreIPAddresses(string ipAddress)
//{
//    List<string> result = new List<string>();
//    void BackTracking(List<string> ips, string remain, int level)
//    {
//        if(string.IsNullOrEmpty(remain) && level == 4)
//        {
//            result.Add(string.Join(".", ips));
//            return;
//        }
//        if (string.IsNullOrEmpty(remain) || level > 3 || remain.Length < 4 - level) return;
//        for(int i = 1; i <= 3; i++)
//        {
//            if (i > remain.Length) continue;
//            if (remain[0] == '0' && i > 1) continue;
//            int num = int.Parse(remain.Substring(0, i));
//            if (num > 255) continue;
//            ips.Add(remain.Substring(0, i));
//            BackTracking(ips, remain.Substring(i), level + 1);
//            ips.RemoveAt(ips.Count - 1);
//        }
//    }
//    BackTracking(new List<string>(), ipAddress, 0);

//    return result;
//}

//PrintListArray5(RestoreIPAddresses("11141114111411141114"));

//bool StoneGame(int[] stones)
//{
//    int DP(int l, int r)
//    {
//        if (l == r) return stones[l];
//        return Math.Max(stones[l] - DP(l + 1, r), stones[r] - DP(l, r - 1));
//    }

//    var x = DP(0, stones.Length - 1);
//    return x > 0;
//}

//Console.WriteLine(StoneGame(new int[] { 3, 7, 2, 3 }));

//bool SubtreeofAnotherTree(TreeNode root, TreeNode sub)
//{
//    bool DFS(TreeNode? node)
//    {
//        if(node == null) return false;
//        if(node.Value == sub.Value)
//        {
//            var res = Compare(node, sub);
//            if(res) return true;
//        }
//        return DFS(node?.Left) || DFS(node?.Right);
//    }
//    bool Compare(TreeNode? sub1,  TreeNode? sub2) 
//    {
//        if (sub1 == null && sub2 == null) return true;
//        if (sub1 == null || sub2 == null || sub1?.Value != sub2?.Value) return false;

//        return Compare(sub1?.Left, sub2?.Left) && Compare(sub1?.Right, sub2?.Right);
//    }
//    return DFS(root);
//}

//Console.WriteLine(SubtreeofAnotherTree(treeNode4, treeNode2));

//void TimeBasedKeyValueStore(List<string> commands, List<List<string>> data)
//{
//    Dictionary<string, List<(int time, string val)>> store = new Dictionary<string, List<(int, string)>>();

//    void set(string key, string value, int timestamp)
//    {
//        if (!store.ContainsKey(key)) store[key] = new List<(int, string)>();
//        store[key].Add((timestamp,  value));
//    }

//    string get(string key, int timestamp)
//    {
//        var list = store[key];
//        int l = 0, r = list.Count, p = ((r - l) / 2) + l, len = store.Count;

//        while(l < r)
//        {
//            if (timestamp >= list[p].time && (p + 1 >= len || (p + 1 < len && timestamp < list[p + 1].time)))
//            {
//                return list[p].val;
//            }else if(timestamp > list[p].time)
//            {
//                r = p - 1;
//                p = ((r - l) / 2) + l;
//            }
//            else
//            {
//                l = p + 1;
//                p = ((r - l) / 2) + l;
//            }
//        }
//        return "";
//    }

//    for (int i = 0; i < commands.Count; i++)
//    {
//        var cmd = commands[i];
//        if(cmd == "set")
//        {
//            set(data[i][0], data[i][1], int.Parse(data[i][2]));
//            Console.WriteLine("");
//        }else if(cmd == "get")
//        {
//            Console.WriteLine(get(data[i][0], int.Parse(data[i][1])));
//        }
//    }
//}

//List<string> cmd = new List<string>() { "set", "get", "get", "set", "get", "get" };
//List<List<string>> data = new List<List<string>>()
//{
//    new List<string>(){"foo", "bar", "1"},
//    new List<string>(){"foo", "1"},
//    new List<string>(){"foo", "1"},
//    new List<string>(){"foo", "bar2", "4"},
//    new List<string>(){"foo", "4"},
//    new List<string>(){"foo", "5"},
//};

//TimeBasedKeyValueStore(cmd, data);

//bool ValidPalindrome(string s)
//{
//    int l = 0, r = s.Length - 1;
//    while(l < r)
//    {
//        char cLeft = isAlphanumeric(s[l]);
//        if (cLeft == ' ') {
//            l++;
//            continue;
//        }
//        char cRight = isAlphanumeric(s[r]);
//        if (cRight == ' ')
//        {
//            r--;
//            continue;
//        }

//        if (cLeft != cRight)
//        {
//            return false;
//        }
//        l++;
//        r--;
//    }
//    return true;
//}

//char isAlphanumeric(char c)
//{
//    if (c >= 'a' && c <= 'z' || c >= '0' && c <= '9')
//    {
//        return c;
//    }
//    else if (c >= 'A' && c <= 'Z')
//    {
//        return (char)(c + 32);
//    }
//    return ' ';
//}

//Console.WriteLine(ValidPalindrome("A man, a plan, a canal: Panama"));

//int BestTimeBuyandSellStockwithCooldown(int[] prices)
//{
//    int len = prices.Length;
//    int max = 0;
//    Dictionary<(int i, bool a), int> dp = new Dictionary<(int i, bool a), int>();


//    int BackTracking(int index, bool buy)
//    {
//        if (index >= len)
//        {
//            return 0;
//        }
//        if (dp.ContainsKey((index, buy))) return dp[(index, buy)];

//        int stall = BackTracking(index + 1, buy);
//        if (buy)
//        {
//            int bought = BackTracking(index + 1, !buy) - prices[index];
//            dp[(index, buy)] = Math.Max(bought, stall);
//        }
//        else
//        {
//            int sale = BackTracking(index + 2, !buy) + prices[index];
//            dp[(index, buy)] = Math.Max(sale, stall);
//        }
//        return dp[(index, buy)];
//    }
//    return BackTracking(0, true);
//}

//Console.WriteLine(BestTimeBuyandSellStockwithCooldown(new int[] { 1, 2, 3, 0, 2 }));

//int NonoverlappingIntervals(int[][] intervals)
//{
//    Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));
//    int remove = 0;
//    int start1 = 0, end1 = 0;
//        start1 = intervals[0][0];
//        end1 = intervals[0][1];
//    for(int i = 1; i  < intervals.Length; i++)
//    {
//        int start2 = intervals[i][0];
//        int end2 = intervals[i][1];
//        if(start2 < end1)
//        {
//            if (end2 <= end1)
//            {
//                start2 = start1;
//                end2 = end1;
//            }
//            remove += 1;
//        }
//    }
//    return remove;
//}

//Console.WriteLine(NonoverlappingIntervals(new int[2][]
//{
//    new int[2]{1,2 },
//    new int[2]{2,3 },
//}));

//int CarFleet(int[] positions, int[] speeds, int target)
//{
//    PriorityQueue<(int pos, float time), (int pos, float time)> priority = new PriorityQueue<(int pos, float time), (int pos, float time)>();

//    for(int i = 0; i < positions.Length; i++)
//    {
//        int pos = positions[i];
//        int speed = speeds[i];
//        int dis = target - pos;
//        float time = (float)dis / speed;
//        priority.Enqueue((pos, time), (-pos, time));
//    }
//    int fleets = 0;
//    while(priority.Count > 0)
//    {
//        var cFleet = priority.Dequeue();
//        while(priority.Count > 0 && cFleet.time >= priority.Peek().time)
//        {
//            priority.Dequeue();
//        }
//        fleets++;
//    }
//    return fleets;
//}

//Console.WriteLine(CarFleet(new int[] { 0, 2, 4 }, new int[] { 4, 2, 1 }, 100));

//bool IsomorphicStrings(string s, string t)
//{
//    Dictionary<char, char> map = new Dictionary<char, char>();
//    Dictionary<char, char> map2 = new Dictionary<char, char>();

//    for (int i = 0; i < s.Length; i++)
//    {
//        char c = s[i];
//        char c2 = t[i];
//        if (map.ContainsKey(c))
//        {
//            if (map[c] != c2)
//                return false;
//            else continue;
//        }else if (map2.ContainsKey(c2) && map2[c2] != c)
//        {
//            return false;
//        }
//        else
//        {
//            map[c] = c2;
//            map2[c2] = c;
//        }
//    }
//    return true;
//}
//Console.WriteLine(IsomorphicStrings("egf", "add"));

//int Numberof1Bits(int num)
//{
//    int res = 0;
//    while( num > 0)
//    {
//        int one = num & 1;
//        if (one > 0) res++;
//        num = num >> 1;
//    }
//    return res;
//}

//Console.WriteLine(Numberof1Bits(11));

//bool ContainsDuplicate(int[] nums)
//{
//    HashSet<int> ints = new HashSet<int>();
//    for(int i = 0; i <  nums.Length; i++)
//    {
//        if (ints.Contains(nums[i])) return true;
//        ints.Add(nums[i]);
//    }
//    return false;
//}
//Console.WriteLine(ContainsDuplicate(new int[] { 1, 1, 1, 3, 3, 4, 3, 2, 4, 2 }));

//int FindBottomLeftTreeValue(TreeNode root)
//{
//    Queue<TreeNode> queue = new Queue<TreeNode>();
//    queue.Enqueue(root);
//    int val = 0;

//    while (queue.Count > 0)
//    {
//        var node = queue.Dequeue();
//        if (node.Right != null)  queue.Enqueue(node.Right);
//        if(node.Left != null) queue.Enqueue(node.Left);
//        if (queue.Count == 1) { val = queue.Peek().Value.Value; }
//    }
//    return val;
//}

//Console.WriteLine(FindBottomLeftTreeValue(treeNode4));

//void KthLargestElementinaStream(List<int> init, List<int> data, int k)
//{
//    PriorityQueue<int, int> priorityQueue = new PriorityQueue<int, int>();
//    void KthLargest()
//    {
//        for(int i = 0; i < init.Count; i++)
//        {
//            priorityQueue.Enqueue(init[i], init[i]);
//            if (priorityQueue.Count > k) priorityQueue.Dequeue();
//        }
//    }
//    int add(int i)
//    {
//        priorityQueue.Enqueue(i, i);
//        if(priorityQueue.Count > k) priorityQueue.Dequeue();
//        return priorityQueue.Peek();
//    }
//    KthLargest();
//    for (int i = 0; i < data.Count; i++)
//    {
//        Console.WriteLine(add(data[i]));
//    }
//}

//KthLargestElementinaStream(new List<int>() { 4, 5, 8, 2 }, new List<int>() { 3, 5, 10, 9, 4 }, 3);

//bool ValidAnagram(string s, string t)
//{
//    if(s.Length !=  t.Length) return false;
//    Dictionary<char, int> dicS = new Dictionary<char, int>();
//    Dictionary<char, int> dicT = new Dictionary<char, int>();
//    for(int i = 0; i < s.Length; i++)
//    {
//        if (!dicS.ContainsKey(s[i])) dicS[s[i]] = 0;
//        if (!dicT.ContainsKey(t[i])) dicT[t[i]] = 0;
//        dicS[s[i]]++;
//        dicT[t[i]]++;
//    }
//    foreach(char c in dicS.Keys)
//    {
//        if (!dicT.ContainsKey(c) || dicS[c] != dicT[c]) return false;
//    }
//    return true;
//}
//Console.WriteLine(ValidAnagram("rat", "car"));

//int SumofTwoIntegers(int a, int b)
//{
//    while(b > 0)
//    {
//        int carry = (a & b) << 1;
//        a = a ^ b;
//        b = carry;
//    }
//    return a;
//}
//Console.WriteLine(SumofTwoIntegers(3, 5));

//int FindTargetSumWays(int[] nums, int target)
//{
//    //index of nums, total value add till this index, return the combination can be made
//    Dictionary<(int index, int total), int> memo = new Dictionary<(int index, int total), int>();
//    return backtracking(nums, 0, 0, target, memo);
//}
//int backtracking(int[] nums, int index, int total, int target, Dictionary<(int, int), int> memo)
//{
//    if(index == nums.Length)
//    {
//        return total == target ? 1 : 0;
//    }
//    var key = (index, total);
//    if (memo.ContainsKey(key)) return memo[key];

//    int add = backtracking(nums, index + 1, total + nums[index], target, memo);
//    int subtract = backtracking(nums, index + 1, total - nums[index], target, memo);
//    memo[key] = add + subtract;
//    return memo[key];
//}

//Console.WriteLine(FindTargetSumWays(new int[] { 1, 1, 1, 1, 1 }, 3));

//Node RemoveDuplicatesfromSortedList(Node root)
//{
//    var dummy = new Node(-1);
//    dummy.Next = root;
//    Node after = dummy;
//    Node? before = root;
//    while(before != null)
//    {
//        if(after.Value != before.Value)
//        {
//            after.Next = before;
//            after = before;
//        }
//        before = before.Next;
//    }
//    after.Next = before;
//    return dummy.Next;
//}
//PrintLinkedList(RemoveDuplicatesfromSortedList(node1));

//List<int> PartitionLabels(string s)
//{
//    Dictionary<char, int> map = new Dictionary<char, int>();
//    List<int> result = new List<int>();
//    for(int i = 0; i <  s.Length; i++)
//    {
//        map[s[i]] = i;
//    }
//    int current = 0;
//    int end = 0;
//    for(int i = 0; i < s.Length; i++)
//    {
//        char c = s[i];
//        current++;
//        end = Math.Max(end, map[c]);

//        if (i == end)
//        {
//            result.Add(current);
//            current = 0;
//        }
//    }
//    return result;
//}
//PrintListArray4(PartitionLabels("ababcbacadefegdehijhklij"));

//TreeNode TrimaBinarySearchTree(TreeNode root, int low, int high)
//{
//    TreeNode DFS(TreeNode? node)
//    {
//        if (node == null) return node;

//        if(node.Value < low)
//        {
//            node = DFS(node.Right);
//        }
//        if(node.Value > high)
//        {
//            node = DFS(node.Left);
//        }
//        node.Left = DFS(node.Left);
//        node.Right = DFS(node.Right);
//        return node;
//    }
//    return DFS(root);
//}

//PrintTreeBFS(TrimaBinarySearchTree(treeNode4, 3, 7));

//bool CanPlaceFlowers(int[] flowerbed, int n)
//{
//    int left = 0, right = 2, res = 0;
//    for(int i = 0; i< flowerbed.Count(); i++)
//    {
//        if ((i == 0 && flowerbed[i] == 0 && flowerbed[right] == 0) ||
//            (i == n - 1 && flowerbed[i] == 0 && flowerbed[i - 2] == 0) ||
//            (i > 0 && i < n -1 && flowerbed[i - 1] == 0 && flowerbed[i] == 0 && flowerbed[i + 1] == 0))
//        {
//            res++;
//            flowerbed[i] = 1;
//        }
//    }
//    return res == n;
//}

//Console.WriteLine(CanPlaceFlowers(new int[] { 1, 0, 0, 0, 1 }, 1));

//int MaxAreaofIsland(int[][] grid)
//{
//    int max = 0;
//    for (int i = 0; i < grid.Length; i++)
//    {
//        for (int j = 0; j < grid[i].Length; j++)
//        {
//            if (grid[i][j] != 0)
//            {
//                max = Math.Max(max, DFS(grid, i, j, 0));
//            }
//        }
//    }
//    return max;
//}
//int DFS(int[][] grid, int r, int c, int area)
//{
//    int[][] directions = new int[4][]
//    {
//            new int[2]{ 0, 1 },
//            new int[2]{ 1, 0},
//            new int[2]{ 0, - 1},
//            new int[2]{ - 1, 0}
//    };
//    int val = 0;
//    foreach (var dir in directions)
//    {
//        int nR = r + dir[0];
//        int nC = c + dir[1];
//        if (nR >= grid.Length || nC >= grid[0].Length || nR < 0 || nC < 0 || grid[nR][nC] == 0) { continue; }
//        grid[nR][nC] = 0;
//        val++;
//        val += DFS(grid, nR, nC, area);
//    }
//    return val;
//}

//Console.WriteLine(MaxAreaofIsland(new int[8][]
//{
//    new int[]{ 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0 },
//    new int[]{ 0,0,0,0,0,0,0,1,1,1,0,0,0 },
//    new int[]{0,1,1,0,1,0,0,0,0,0,0,0,0 },
//    new int[]{ 0,1,0,0,1,1,0,0,1,0,1,0,0 },
//    new int[]{ 0,1,0,0,1,1,0,0,1,1,1,0,0 },
//    new int[]{ 0,0,0,0,0,0,0,0,0,0,1,0,0 },
//    new int[]{ 0,0,0,0,0,0,0,1,1,1,0,0,0 },
//    new int[]{0,0,0,0,0,0,0,1,1,0,0,0,0 },
//}));

//bool PartitiontoKEqualSumSubsets(List<int> nums, int k)
//{
//    int sum = nums.Sum();
//    if (sum % k != 0) return false;
//    int avarage = sum / k;

//    bool BackTracking(List<int> remains, int current, HashSet<int> used)
//    {
//        if (remains.Count == used.Count && current == avarage) return true;
//        if (current == avarage) current = 0;
//        if (current > avarage) return false;
//        for (int i = 0; i < remains.Count; i++)
//        {
//            if (used.Contains(i) || current + remains[i] > avarage) continue;
//            used.Add(i);
//            var res = BackTracking(remains, current + remains[i], used);
//            if (res) return res;
//            used.Remove(i);
//        }
//        return false;
//    }

//    return BackTracking(nums, 0, new HashSet<int>());
//}

//Console.WriteLine(PartitiontoKEqualSumSubsets(new List<int>() { 4, 3, 2, 3, 5, 2, 1 }, 4));

//List<int> FindAllAnagramsinaString(string s, string p)
//{
//    List<int> result = new List<int>();
//    Dictionary<char, int> mapS = new Dictionary<char, int>();
//    Dictionary<char, int> mapP = new Dictionary<char, int>();
//    int left = 0;

//    for(int i = 0; i < p.Length; i++)
//    {
//        char c = s[i];
//        if (!mapP.ContainsKey(c)) mapP[c] = 0;
//        mapP[c]++;
//        if (!mapS.ContainsKey(c)) mapS[c] = 0;
//        mapS[c]++;
//    }
//    checkAnagram();
//    for (int right = p.Length; right < s.Length; right++) { 
//        char c = s[right];
//        if (!mapS.ContainsKey(c)) mapS[c] = 0;
//        mapS[c]++;

//        char cLeft = s[left];
//        mapS[cLeft]--;
//        if (mapS[cLeft] == 0) mapS.Remove(cLeft);
//        left++;
//        checkAnagram();
//    }
//    void checkAnagram()
//    {
//        if (mapS.Count != mapP.Count) return;
//        int count = 0;
//        foreach (char c in mapP.Keys)
//        {
//            if (!mapS.ContainsKey(c)) continue;
//            if (mapS[c] == mapP[c]) count++;
//        }
//        if (count == mapP.Count) result.Add(left);
//    }
//    return result;
//}

//PrintListArray4(FindAllAnagramsinaString("cbaebabacd", "abc"));

//int FindtheIndexoftheFirstOccurrenceinaString(string haystack, string needle)
//{
//    int i = 0, hs = 0;
//    for (; hs < haystack.Length; hs++)
//    {
//        while (i < haystack.Length - hs)
//        {
//            if (i == needle.Length) return hs;
//            if (haystack[hs + i] == needle[i])
//                i++;
//            else break;
//        }
//        i = 0;
//    }
//    return -1;
//}
//Console.WriteLine(FindtheIndexoftheFirstOccurrenceinaString("asadbutsad", "sad"));

//int IntegerBreak(int n)
//{
//    if (n == 2)
//        return 1;
//    if (n == 3)
//        return 2;


//    var dp = new int[n + 1];
//    dp[2] = 1;


//    for (int i = 3; i <= n; i++)
//        for (int j = 1; j < i; j++)
//            dp[i] = Math.Max(dp[i], Math.Max(j * (i - j), j * dp[i - j]));

//    return dp[n];
//}
//Console.WriteLine(IntegerBreak(4));

//Player player = new Player();
//var party = new Party();
//player.OnAchievementUnlock += party.PartyPoint;

//await player.AddPoints(50);
//await player.AddPoints(30);
//await player.AddPoints(101);

//Dictionary<string, int> keyValuePairs = new Dictionary<string, int>();
//keyValuePairs["a"] = 1;
//keyValuePairs["b"] = 2;
//keyValuePairs["c"] = 3;
//Dictionary<string, int> keyValuePairs1 = keyValuePairs.ToDictionary();
//keyValuePairs1["c"] = 4;

//Console.ReadLine();

//bool MatchstickstoSquare(List<int> sticks)
//{
//    int total = sticks.Sum();
//    if (total % 4 != 0) return false;
//    int length = total / 4;
//    int[] sides = new int[4];
//    sticks.Sort((a, b) => b.CompareTo(a));
//    if (sticks[0] > length) return false;

//    bool DFS(int index)
//    {
//        if (index == sticks.Count) return true;

//        for (int j = 0; j < 4; j++)
//        {
//            if (sides[j] + sticks[index] <= length)
//            {
//                sides[j] += sticks[index];
//                if (DFS(index + 1)) return true;
//                sides[j] -= sticks[index];
//            }
//        }
//        return false;
//    }

//    return DFS(0);
//}
//Console.WriteLine(MatchstickstoSquare(new List<int>() { 1, 1, 2, 2, 2 }));

//Console.WriteLine(MatchstickstoSquare(new List<int>() { 3, 3, 3, 3, 4 }));

//int MajorityElement(List<int> nums)
//{
//    int times = 0;
//    int majority = -1;

//    foreach(var num in nums){
//        if (times == 0)
//        {
//            majority = num;
//            times += 1;
//            continue;
//        }
//        if (num != majority)
//        {
//            times -= 1;
//            continue;
//        }
//        times++;
//    }

//    return majority;
//}

//Console.WriteLine(MajorityElement(new List<int>() { 2, 2, 1, 1, 1, 2, 2 }));

//bool PermutationinString(string s1, string s2)
//{
//    if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2) || s1.Length > s2.Length) return false;

//    Dictionary<char, int> map = new Dictionary<char, int>();
//    for(int i = 0; i < s1.Length; i++)
//    {
//        if (!map.ContainsKey(s1[i])) map[s1[i]] = 0;
//        map[s1[i]]++;
//    }

//    Dictionary<char, int> mapSub2 = new Dictionary<char, int>();
//    for (int i = 0; i < s1.Length; i++)
//    {
//        char c = s2[i];
//        if (map.ContainsKey(c))
//        {
//            if (!mapSub2.ContainsKey(c)) mapSub2[c] = 0;
//            mapSub2[(char)c]++;
//        }
//    }
//    if (CompareDictionary(map, mapSub2)) return true;
//    int left = 0;

//    for (int right = s1.Length; right < s2.Length; right++) { 
//        if(!mapSub2.ContainsKey(s2[right])) mapSub2[s2[right]] = 0;
//        mapSub2[s2[right]]++;
//        mapSub2[s2[left]]--;
//        if (mapSub2[s2[left]] == 0) mapSub2.Remove(s2[left]);
//        if (CompareDictionary(map, mapSub2)) return true;
//    }
//    return false;
//}

//bool CompareDictionary(Dictionary<char, int> d1,  Dictionary<char, int> d2)
//{
//    if(d1.Count != d2.Count) return false;
//    foreach (var item in d1.Keys)
//    {
//        if (!d2.ContainsKey(item) || (d1[item] != d2[item])) return false;
//    }
//    return true;
//}

//void ImplementStackusingQueues(List<string> commands, List<int> data)
//{
//    Queue<int> queue = new Queue<int>();
//    void MyStack() {
//        queue = new Queue<int>();
//    }

//    void push(int x)
//    {
//        queue.Enqueue(x);
//    }

//    int pop()
//    {
//        int length = queue.Count;
//        for (int i = 0; i < length - 1; i++) { 
//            int val = queue.Dequeue();
//            queue.Enqueue(val);
//        }
//        return queue.Dequeue();
//    }

//    int top()
//    {
//        return queue.Last();
//    }

//    bool empty()
//    {
//        if (queue.Count == 0) return true;
//        return false;
//    }
//    for(int i = 0; i < commands.Count; i++)
//    {
//        if(commands[i] == "MyStack")
//        {
//            MyStack();
//            Console.WriteLine();
//        }
//        else if (commands[i] == "push")
//        {
//            push(data[i]);
//            Console.WriteLine();
//        }
//        else if (commands[i] == "top")
//        {
//            Console.WriteLine(top());
//        }
//        else if (commands[i] == "empty")
//        {
//            Console.WriteLine(empty());
//        }
//        else if (commands[i] == "pop")
//        {
//            Console.WriteLine(pop());
//        }
//    }
//}
//List<string> commands = new List<string>() { "MyStack", "push", "push", "top", "pop", "empty" };
//List<int> data = new List<int> { 0, 1, 2, 0, 0, 0 };

//ImplementStackusingQueues(commands, data);

//int NumberofLongestIncreasingSubsequence(List<int> nums)
//{
//    if (nums.Sum() == 0) return 0;
//    Dictionary<int, (int, int)> dp = new Dictionary<int, (int, int)>();
//    int lenLIS = 0, res = 0;

//    for(int i = nums.Count - 1; i >= 0; i--)
//    {
//        int maxLen = 1, maxCnt = 1;
//        for(int j = i + 1; j < nums.Count; j++)
//        {
//            if (nums[j] > nums[i])
//            {
//                var (len, count) = dp[j];
//                if(len + 1 > maxLen)
//                {
//                    maxLen = len + 1;
//                    maxCnt = count;
//                }else if(len + 1 == maxLen)
//                {
//                    maxCnt += count;
//                }
//            }
//        }

//        if(maxLen > lenLIS)
//        {
//            lenLIS = maxLen;
//            res = maxCnt;
//        }else if(maxLen == lenLIS)
//        {
//            res += maxCnt;
//        }
//        dp[i] = (maxLen,  maxCnt);
//    }
//    return res;
//}

//Console.WriteLine(NumberofLongestIncreasingSubsequence(new List<int> { 2, 2, 2, 2, 2 }));

//bool CanFinish(int numCourses, int[][] prerequisites)
//{
//    List<int>[] graph = new List<int>[numCourses];
//    for (int i = 0; i < numCourses; i++)
//        graph[i] = new List<int>();

//    int[] indegree = new int[numCourses];

//    foreach (var pair in prerequisites)
//    {
//        int course = pair[0];
//        int pre = pair[1];
//        graph[pre].Add(course);
//        indegree[course]++;
//    }

//    Queue<int> queue = new Queue<int>();
//    for (int i = 0; i < numCourses; i++)
//    {
//        if (indegree[i] == 0)
//            queue.Enqueue(i);
//    }

//    int count = 0;

//    while (queue.Count > 0)
//    {
//        int current = queue.Dequeue();
//        count++;

//        foreach (int neighbor in graph[current])
//        {
//            indegree[neighbor]--;
//            if (indegree[neighbor] == 0)
//                queue.Enqueue(neighbor);
//        }
//    }

//    return count == numCourses;
//}

//Dictionary<int, List<(int neighbor, int weight)>> graph = new Dictionary<int, List<(int, int)>>();

//int Dijkstra(int start, int n)
//{
//    Dictionary<int, int> dist = new Dictionary<int, int>();
//    for (int i = 0; i < n; i++) dist[i] = int.MaxValue;
//    dist[start] = 0;

//    // PriorityQueue: element = node, priority = distance
//    var pq = new PriorityQueue<int, int>();
//    dist[start] = 0;
//    pq.Enqueue(start, 0);

//    while (pq.Count > 0)
//    {
//        int current = pq.Dequeue();
//        int currentDist = dist[current];

//        foreach (var (neighbor, weight) in graph.GetValueOrDefault(current, new List<(int, int)>()))
//        {
//            int newDist = currentDist + weight;
//            if (!dist.ContainsKey(neighbor) || newDist < dist[neighbor])
//            {
//                dist[neighbor] = newDist;
//                pq.Enqueue(neighbor, newDist);
//            }
//        }
//    }


//    return dist[n];
//}

//bool IsInterleave(string s1, string s2, string s3)
//{
//    if (s1.Length + s2.Length != s3.Length)
//        return false;

//    var memo = new Dictionary<(int, int), bool>();

//    bool Dfs(int i, int j)
//    {
//        if (i == s1.Length && j == s2.Length)
//            return true;

//        if (memo.ContainsKey((i, j)))
//            return memo[(i, j)];

//        int k = i + j;

//        bool res = false;

//        // Option 1: take from s1
//        if (i < s1.Length && s1[i] == s3[k])
//            res = Dfs(i + 1, j);

//        // Option 2: take from s2
//        if (!res && j < s2.Length && s2[j] == s3[k])
//            res = Dfs(i, j + 1);

//        memo[(i, j)] = res;
//        return res;
//    }

//    return Dfs(0, 0);
//}


//Console.WriteLine(IsInterleave("ab", "cd", "abcd"));

//List<int> LexicalOrder(int num)
//{
//    var res = new List<int>();
//    if(num == 0) return res;

//    for(int i = 1; i <= 9; i++)
//    {
//        res.Add(i);
//        DFS(i, num, res);
//    }
//    void DFS(int i, int num, List<int> res)
//    {
//        if (i > num) return;

//        for(int j = 1; j <= 9; j++)
//        {
//            int newI = i * 10 + j;
//            if (newI > num) break;
//            res.Add(newI);
//            DFS(newI, num, res);
//        }
//    }
//    return res;
//}

//PrintListArray4(LexicalOrder(13));

int ContainerWithMostWater(int[] heights)
{
    if (heights.Length < 2) return 0;
    int max = 0;
    int left = 0, right = heights.Length - 1;
    while (left < right)
    {
        int currentHeight = Math.Min(heights[left], heights[right]);
        int distance = right - left;
        if (currentHeight * distance > max) max = currentHeight * distance;
        if (heights[left] < heights[right]) left++;
        else right--;
    }
    return max;
}

Console.WriteLine(ContainerWithMostWater(new int[] { 1, 1, 1, 1, 1 }));