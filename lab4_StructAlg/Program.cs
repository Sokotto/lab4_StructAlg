using System;
using System.Collections.Generic;
using System.Linq;

namespace lab4_StructAlg
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("ЗАДАНИЕ 1: Поиск в глубину (DFS)");
            Task1_DFS();
            Console.WriteLine();

            Console.WriteLine("ЗАДАНИЕ 2: Поиск в ширину (BFS) и циклы");
            Task2_BFS();
            Console.WriteLine();

            Console.WriteLine("ЗАДАНИЕ 3: Алгоритм Дейкстры");
            Task3_Dijkstra();
            Console.WriteLine();

            Console.WriteLine("ЗАДАНИЕ 4: Обходы бинарного дерева");
            Task4_TreeTraversals();
        }

        #region Задание 1
        static void Task1_DFS()
        {
            string[] names = { "A", "B", "C", "D", "E", "F", "G", "H" };
            int n = names.Length;
            List<int>[] adj = new List<int>[n];
            for (int i = 0; i < n; i++) adj[i] = new List<int>();
            adj[0].Add(6);
            adj[1].Add(2);
            adj[1].Add(4);
            adj[2].Add(3);
            adj[3].Add(7);
            adj[4].Add(3);
            adj[5].Add(2);
            adj[5].Add(4);
            adj[6].Add(5);
            adj[7].Add(6);
            for (int i = 0; i < n; i++) adj[i].Sort();

            int[] pre = new int[n];
            int[] post = new int[n];
            int[] visited = new int[n];
            int time = 1;

            void DFS(int u)
            {
                visited[u] = 1;
                pre[u] = time++;

                foreach (int v in adj[u])
                {
                    string edgeType = "";
                    if (visited[v] == 0)
                    {
                        edgeType = "Древесное (Tree)";
                        Console.WriteLine($"Ребро {names[u]} -> {names[v]}: {edgeType}");
                        DFS(v);
                    }
                    else if (visited[v] == 1)
                    {
                        edgeType = "Обратное (Back) - Сигнализирует о цикле!";
                        Console.WriteLine($"Ребро {names[u]} -> {names[v]}: {edgeType}");
                    }
                    else
                    {
                        if (pre[u] < pre[v])
                            edgeType = "Прямое (Forward)";
                        else
                            edgeType = "Перекрёстное (Cross)";
                        Console.WriteLine($"Ребро {names[u]} -> {names[v]}: {edgeType}");
                    }
                }

                visited[u] = 2;
                post[u] = time++;
            }
            for (int i = 0; i < n; i++)
            {
                if (visited[i] == 0)
                {
                    DFS(i);
                }
            }

            Console.WriteLine("\n[Pre- и Post- значения для каждой вершины]:");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Вершина {names[i]}: pre = {pre[i]}, post = {post[i]}");
            }
        }
        #endregion

        #region Задание 2
        static void Task2_BFS()
        {
            string[] names = { "A", "B", "C", "D", "E", "F", "G", "H" };
            int n = names.Length;

            List<int>[] adj = new List<int>[n];
            for (int i = 0; i < n; i++) adj[i] = new List<int>();
            adj[0].Add(5);
            adj[1].Add(0);
            adj[1].Add(2);
            adj[1].Add(4);
            adj[3].Add(2);
            adj[4].Add(5);
            adj[5].Add(1);
            adj[6].Add(3);
            adj[7].Add(6);
            adj[7].Add(4);

            Console.WriteLine("1. Демонстрация работы BFS (начиная с вершины H):");
            bool[] visitedBFS = new bool[n];
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(7);
            visitedBFS[7] = true;

            while (queue.Count > 0)
            {
                int curr = queue.Dequeue();
                Console.Write(names[curr] + " ");

                foreach (int neighbor in adj[curr])
                {
                    if (!visitedBFS[neighbor])
                    {
                        visitedBFS[neighbor] = true;
                        queue.Enqueue(neighbor);
                    }
                }
            }
            Console.WriteLine();

            Console.WriteLine("\n2. Анализ цикличности:");

            int[] index = new int[n];
            int[] lowlink = new int[n];
            bool[] onStack = new bool[n];
            Stack<int> stack = new Stack<int>();
            int idx = 0;
            int[] componentId = new int[n];
            int compCount = 0;

            for (int i = 0; i < n; i++) { index[i] = -1; lowlink[i] = -1; }

            void StrongConnect(int u)
            {
                index[u] = idx;
                lowlink[u] = idx;
                idx++;
                stack.Push(u);
                onStack[u] = true;

                foreach (int v in adj[u])
                {
                    if (index[v] == -1)
                    {
                        StrongConnect(v);
                        lowlink[u] = Math.Min(lowlink[u], lowlink[v]);
                    }
                    else if (onStack[v])
                    {
                        lowlink[u] = Math.Min(lowlink[u], index[v]);
                    }
                }

                if (lowlink[u] == index[u])
                {
                    compCount++;
                    int v;
                    do
                    {
                        v = stack.Pop();
                        onStack[v] = false;
                        componentId[v] = compCount;
                    } while (u != v);
                }
            }

            for (int i = 0; i < n; i++)
            {
                if (index[i] == -1) StrongConnect(i);
            }
            int[] compSizes = new int[compCount + 1];
            for (int i = 0; i < n; i++) compSizes[componentId[i]]++;

            bool hasCycles = compSizes.Any(s => s > 1);
            Console.WriteLine(hasCycles ? "Граф является ЦИКЛИЧЕСКИМ." : "Граф является АЦИКЛИЧЕСКИМ.");

            Console.WriteLine("\nДуги, входящие в циклы (остающиеся после исключения остальных):");
            for (int u = 0; u < n; u++)
            {
                foreach (int v in adj[u])
                {
                    if (componentId[u] == componentId[v] && compSizes[componentId[u]] > 1)
                    {
                        Console.WriteLine($"{names[u]} -> {names[v]}");
                    }
                }
            }
        }
        #endregion

        #region Задание 3
        static void Task3_Dijkstra()
        {
            int INF = 999999;
            string[] names = { "a", "b", "c", "d", "e", "f", "g" };
            int n = names.Length;

            int[,] W = {
                { 0,   1,   1,   INF, 1,   INF, 1   },
                { 1,   0,   1,   1,   INF, 3,   INF },
                { INF, 2,   0,   4,   INF, 2,   INF },
                { INF, 2,   INF, 0,   1,   2,   INF },
                { 1,   INF, INF, 3,   0,   INF, 1   },
                { INF, 6,   2,   3,   INF, 0,   1   },
                { 3,   INF, INF, INF, 1,   2,   0   }
            };

            int startNode = 5;
            int[] dist = new int[n];
            bool[] shortestPathTreeSet = new bool[n];
            int[] parent = new int[n];

            for (int i = 0; i < n; i++)
            {
                dist[i] = INF;
                shortestPathTreeSet[i] = false;
                parent[i] = -1;
            }

            dist[startNode] = 0;

            for (int count = 0; count < n - 1; count++)
            {
                int min = INF, min_index = -1;
                for (int v = 0; v < n; v++)
                {
                    if (!shortestPathTreeSet[v] && dist[v] <= min)
                    {
                        min = dist[v];
                        min_index = v;
                    }
                }

                if (min_index == -1) break;

                int u = min_index;
                shortestPathTreeSet[u] = true;

                for (int v = 0; v < n; v++)
                {
                    if (!shortestPathTreeSet[v] && W[u, v] != INF && dist[u] != INF && dist[u] + W[u, v] < dist[v])
                    {
                        dist[v] = dist[u] + W[u, v];
                        parent[v] = u;
                    }
                }
            }

            Console.WriteLine($"Кратчайшие расстояния из вершины '{names[startNode]}':");
            for (int i = 0; i < n; i++)
            {
                string pathStr = GetPath(parent, i, names);
                Console.WriteLine($"До вершины '{names[i]}': Расстояние = {(dist[i] == INF ? "Infinity" : dist[i].ToString())}, Путь: {pathStr}");
            }
        }

        static string GetPath(int[] parent, int j, string[] names)
        {
            if (j == -1) return "";
            List<string> path = new List<string>();
            int curr = j;
            while (curr != -1)
            {
                path.Add(names[curr]);
                curr = parent[curr];
            }
            path.Reverse();
            return string.Join(" -> ", path);
        }
        #endregion

        #region Задание 4: Обходы дерева
        class TreeNode
        {
            public char Value;
            public TreeNode Left;
            public TreeNode Right;
            public TreeNode(char val) { Value = val; }
        }

        static void Task4_TreeTraversals()
        {
            TreeNode root = new TreeNode('A');
            root.Left = new TreeNode('B');
            root.Right = new TreeNode('C');

            root.Left.Left = new TreeNode('D');
            root.Left.Right = new TreeNode('E');

            root.Left.Right.Left = new TreeNode('H');
            root.Left.Right.Left.Right = new TreeNode('G');

            root.Right.Right = new TreeNode('F');
            root.Right.Right.Right = new TreeNode('I');

            List<char> preOrderList = new List<char>();
            List<char> inOrderList = new List<char>();
            List<char> postOrderList = new List<char>();

            void PreOrder(TreeNode node)
            {
                if (node == null) return;
                preOrderList.Add(node.Value);
                PreOrder(node.Left);
                PreOrder(node.Right);
            }
            void InOrder(TreeNode node)
            {
                if (node == null) return;
                InOrder(node.Left);
                inOrderList.Add(node.Value);
                InOrder(node.Right);
            }
            void PostOrder(TreeNode node)
            {
                if (node == null) return;
                PostOrder(node.Left);
                PostOrder(node.Right);
                postOrderList.Add(node.Value);
            }

            PreOrder(root);
            InOrder(root);
            PostOrder(root);

            Console.WriteLine("Прямой обход (Pre-order):       " + string.Join(" -> ", preOrderList));
            Console.WriteLine("Симметричный обход (In-order):  " + string.Join(" -> ", inOrderList));
            Console.WriteLine("Обратный обход (Post-order):    " + string.Join(" -> ", postOrderList));
        }
        #endregion
    }
}
