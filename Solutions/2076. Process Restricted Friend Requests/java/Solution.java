class Solution {
    public boolean[] friendRequests(int n, int[][] restrictions, int[][] requests) {
        int[] parent = new int[n];
        BitSet[] members = new BitSet[n];
        BitSet[] restricted = new BitSet[n];

        for (int i = 0; i < n; i++) {
            parent[i] = i;
            members[i] = new BitSet(n);
            members[i].set(i);
            restricted[i] = new BitSet(n);
        }

        for (int[] r : restrictions) {
            restricted[r[0]].set(r[1]);
            restricted[r[1]].set(r[0]);
        }

        boolean[] result = new boolean[requests.length];

        for (int i = 0; i < requests.length; i++) {
            int ru = find(parent, requests[i][0]);
            int rv = find(parent, requests[i][1]);

            if (ru == rv) {
                result[i] = true;
            } else if (members[ru].intersects(restricted[rv])) {
                result[i] = false;
            } else {
                parent[rv] = ru;
                members[ru].or(members[rv]);
                restricted[ru].or(restricted[rv]);
                result[i] = true;
            }
        }

        return result;
    }

    private int find(int[] parent, int i) {
        while (parent[i] != i) {
            parent[i] = parent[parent[i]];
            i = parent[i];
        }
        return i;
    }
}