using System;
using System.Collections.Generic;
using System.Linq;

public class Interview
{

    public static class RollingAlerts
    {
        public static List<string> Detect(IEnumerable<string> lines)
        {
            var windows = new Dictionary<(string, string), Queue<long>>();
            var lastAlert = new Dictionary<(string, string), long>();
            var result = new List<string>();

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length != 4) continue;

                // NumberStyles.None requires digits only.
                if (!long.TryParse(parts[0], out long t)) continue;

                string merchant = parts[1];
                string code = parts[2];
                if (merchant.Length == 0 || code.Length == 0) continue;
                if (parts[3] != "FAIL") continue; // OK or invalid status

                var key = (merchant, code);
                if (!windows.ContainsKey(key))
                    windows[key] = new Queue<long>();

                Queue<long> window = windows[key];

                while (window.Count > 0 && t - window.Peek() > 20)
                    window.Dequeue();

                window.Enqueue(t);
                if (window.Count != 3) continue;

                if (lastAlert.ContainsKey(key) &&
                    t - lastAlert[key] < 25)
                    continue;

                result.Add($"{t},{merchant},{code},3");
                lastAlert[key] = t;
            }

            return result;
        }
    }

    class LoadBalancer
    {
        private int[] loads;
        private Dictionary<string, int> connections =
            new Dictionary<string, int>();

        public LoadBalancer(int n)
        {
            loads = new int[n];
        }

        public int Connect(string connectionId)
        {
            if (connections.ContainsKey(connectionId))
                return connections[connectionId];

            if (loads.Length == 0) return -1;

            // Scan in ID order; ties keep the smaller server ID.
            int best = 0;
            for (int i = 1; i < loads.Length; i++)
            {
                if (loads[i] < loads[best])
                    best = i;
            }

            loads[best]++;
            connections[connectionId] = best;
            return best;
        }

        public void Disconnect(string connectionId)
        {
            if (!connections.ContainsKey(connectionId)) return;

            int id = connections[connectionId];
            loads[id]--;
            connections.Remove(connectionId);
        }
    }

    //LRU cache, using linkedlist so that most recent get is brought to front
    class LRUCache
    {
        private int capacity;
        private LinkedList<(int key, int value)> list = new();
        private Dictionary<int, LinkedListNode<(int key, int value)>> map = new();

        public LRUCache(int capacity)
        {
            if (capacity <= 0) throw new ArgumentException("invalid capcity");
            this.capacity = capacity;

        }

        public int Get(int key)
        {
            if(!map.TryGetValue(key, out var node)) return -1;
            list.Remove(node);
            list.AddFirst(node);
            return node.Value.value;
        }

        public void Put(int key, int value)
        {
            if (map.TryGetValue(key,out var node))
            {
                node.Value = (key,value);
                list.Remove(node);
                list.AddFirst(node);
                return;
            }

            if(map.Count == capacity)
            {
                 // The list is nonempty because capacity is positive.
                var oldest = list.Last;
                if (oldest != null)
                {
                    map.Remove(oldest.Value.key);
                    list.RemoveLast();
                }
            }

            map[key] = list.AddFirst((key,value));
        }
    }

    class ShippingRoutes
    {
        // from,(to,cost)
        private Dictionary<string, List<(string to, long cost)>> graph = new();

        public void AddRoute(string from, string to, long cost)
        {
            if(cost < 0) throw new ArgumentException("negtive cost");
            if(!graph.ContainsKey(from))
                graph[from] = new List<(string to, long cost)>();

            graph[from].Add((to,cost));
        }

        public long CheapestRoute(string source, string destination)
        {
            var dist = new Dictionary<string,long>();
            var pq = new PriorityQueue<string, long>();

            dist[source] = 0;
            pq.Enqueue(source,0);

            while(pq.TryDequeue(out string city, out long cost))
            {
                if (cost != dist[city]) continue;//outdated?
                if(city == destination) return cost;
                if (!graph.ContainsKey(city)) continue;

                foreach (var edge in graph[city])
                {
                    string next = edge.to;
                    if (edge.cost > long.MaxValue - cost) continue; // ?
                    long newCost = cost + edge.cost;

                    if (!dist.ContainsKey(next) || newCost < dist[next])
                    {
                        dist[next] = newCost;
                        pq.Enqueue(next,newCost);
                    }
                }
            }

            return -1;
        }
    }

    public static void Main()
    {
        Console.WriteLine("Hello, World!");
    }
}