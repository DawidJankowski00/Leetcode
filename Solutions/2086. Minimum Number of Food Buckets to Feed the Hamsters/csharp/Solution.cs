public class Solution {
    public int MinimumBuckets(string hamsters) {
        int n = hamsters.Length;
        int buckets = 0;
        int i = 0;

        while (i < n) {
            if (hamsters[i] == 'H') {
                if (i + 1 < n && hamsters[i + 1] == '.') {
                    buckets++;
                    i += 3;
                } else if (i > 0 && hamsters[i - 1] == '.') {
                    buckets++;
                    i++;
                } else {
                    return -1;
                }
            } else {
                i++;
            }
        }

        return buckets;
    }
}