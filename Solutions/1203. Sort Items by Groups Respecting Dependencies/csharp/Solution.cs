public class Solution {
    public int[] SortItems(int n, int m, int[] group, IList<IList<int>> beforeItems) {
        int groupId = m;
        for (int i = 0; i < n; i++) {
            if (group[i] == -1) {
                group[i] = groupId++;
            }
        }

        var itemGraph = new List<int>[n];
        int[] itemIndegree = new int[n];
        for (int i = 0; i < n; i++) itemGraph[i] = new List<int>();

        var groupGraph = new List<int>[groupId];
        int[] groupIndegree = new int[groupId];
        for (int i = 0; i < groupId; i++) groupGraph[i] = new List<int>();

        for (int curr = 0; curr < n; curr++) {
            foreach (int prev in beforeItems[curr]) {
                itemGraph[prev].Add(curr);
                itemIndegree[curr]++;

                if (group[prev] != group[curr]) {
                    groupGraph[group[prev]].Add(group[curr]);
                    groupIndegree[group[curr]]++;
                }
            }
        }

        List<int> itemOrder = TopoSort(itemGraph, itemIndegree);
        List<int> groupOrder = TopoSort(groupGraph, groupIndegree);

        if (itemOrder.Count == 0 || groupOrder.Count == 0) {
            return new int[0];
        }

        var orderedGroups = new List<int>[groupId];
        for (int i = 0; i < groupId; i++) orderedGroups[i] = new List<int>();
        foreach (int item in itemOrder) {
            orderedGroups[group[item]].Add(item);
        }

        int[] result = new int[n];
        int idx = 0;
        foreach (int g in groupOrder) {
            foreach (int item in orderedGroups[g]) {
                result[idx++] = item;
            }
        }

        return result;
    }

    private List<int> TopoSort(List<int>[] graph, int[] indegree) {
        var queue = new Queue<int>();
        for (int i = 0; i < indegree.Length; i++) {
            if (indegree[i] == 0) queue.Enqueue(i);
        }

        var order = new List<int>();
        while (queue.Count > 0) {
            int node = queue.Dequeue();
            order.Add(node);
            foreach (int neighbor in graph[node]) {
                if (--indegree[neighbor] == 0) {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return order.Count == graph.Length ? order : new List<int>();
    }
}