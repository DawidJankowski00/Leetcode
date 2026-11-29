public class Solution {
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests) {
        int words = (n + 63) >> 6;
        int[] parent = new int[n];
        ulong[][] members = new ulong[n][];
        ulong[][] restricted = new ulong[n][];

        for (int i = 0; i < n; i++) {
            parent[i] = i;
            members[i] = new ulong[words];
            restricted[i] = new ulong[words];
            members[i][i >> 6] = 1UL << (i & 63);
        }

        foreach (var r in restrictions) {
            int x = r[0], y = r[1];
            restricted[x][y >> 6] |= 1UL << (y & 63);
            restricted[y][x >> 6] |= 1UL << (x & 63);
        }

        int Find(int i) {
            while (parent[i] != i) {
                parent[i] = parent[parent[i]];
                i = parent[i];
            }
            return i;
        }

        bool[] result = new bool[requests.Length];

        for (int idx = 0; idx < requests.Length; idx++) {
            int ru = Find(requests[idx][0]);
            int rv = Find(requests[idx][1]);

            if (ru == rv) {
                result[idx] = true;
                continue;
            }

            bool conflict = false;
            for (int k = 0; k < words; k++) {
                if ((members[ru][k] & restricted[rv][k]) != 0) {
                    conflict = true;
                    break;
                }
            }

            if (conflict) {
                result[idx] = false;
            } else {
                parent[rv] = ru;
                for (int k = 0; k < words; k++) {
                    members[ru][k] |= members[rv][k];
                    restricted[ru][k] |= restricted[rv][k];
                }
                result[idx] = true;
            }
        }

        return result;
    }
}