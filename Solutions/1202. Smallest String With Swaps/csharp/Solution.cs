public class Solution {
    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs) {
        if (pairs.Count == 0) {
            return s;
        }

        int n = s.Length;
        int[] parent = new int[n];
        int[] rank = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }

        int Find(int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }

        void Union(int x, int y) {
            int rx = Find(x);
            int ry = Find(y);
            if (rx == ry) {
                return;
            }
            if (rank[rx] < rank[ry]) {
                parent[rx] = ry;
            } else if (rank[rx] > rank[ry]) {
                parent[ry] = rx;
            } else {
                parent[ry] = rx;
                rank[rx]++;
            }
        }

        foreach (var pair in pairs) {
            Union(pair[0], pair[1]);
        }

        var groups = new Dictionary<int, List<int>>();
        for (int i = 0; i < n; i++) {
            int root = Find(i);
            if (!groups.TryGetValue(root, out var list)) {
                list = new List<int>();
                groups[root] = list;
            }
            list.Add(i);
        }

        char[] res = s.ToCharArray();
        foreach (var indices in groups.Values) {
            int count = indices.Count;
            if (count == 1) {
                continue;
            }
            char[] chars = new char[count];
            for (int i = 0; i < count; i++) {
                chars[i] = s[indices[i]];
            }
            Array.Sort(chars);
            for (int i = 0; i < count; i++) {
                res[indices[i]] = chars[i];
            }
        }

        return new string(res);
    }
}