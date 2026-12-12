public class Solution {
    public long MaxProduct(int[] nums) {
        long n1 = 0, n2 = 0;
        foreach (int v in nums) {
            long x = v < 0 ? -(long)v : v;
            if (x > n1) {
                n2 = n1;
                n1 = x;
            } else if (x > n2) {
                n2 = x;
            }
        }
        return n1 * n2 * 100_000L;
    }
}